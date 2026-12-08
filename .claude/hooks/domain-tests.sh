#!/usr/bin/env bash
# Stop 훅: 커밋하지 않은 4.Domain 변경이 있으면 컴파일하고 EditMode 테스트를 돌린다.
# 컴파일 오류나 실패한 테스트가 있으면 종료 코드 2로 Claude를 멈추지 못하게 한다.
# 단, 실패한 테스트가 모두 「구현이 없어서」(NotImplementedException) 실패한 것이면 tdd-red 단계로 보고 막지 않는다.

# 훅 입력(JSON)을 읽는다. jq 없이 문자열로 본다.
input="$(cat)"

# 이미 이 훅 때문에 이어서 일하는 중이면 같은 실패로 계속 막히지 않게 끝낸다.
if printf '%s' "$input" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# 프로젝트 루트로 옮긴다.
cd "${CLAUDE_PROJECT_DIR:-$(dirname "$0")/../..}" || exit 0

# 커밋하지 않은 변경(추적하지 않는 파일 포함)에 Assets/02.Scripts 아래 4.Domain 파일이 없으면 끝낸다.
if ! git -c core.quotepath=false status --porcelain --untracked-files=all -- 'Assets/02.Scripts' \
    | grep -q '/4\.Domain/'; then
    exit 0
fi

fail_note='테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다.'
cli_flags=(--no-banner --non-interactive)

# 1. 열려 있는 Unity Editor에서 스크립트를 다시 컴파일한다.
compile_out="$(unity recompile --json "${cli_flags[@]}" 2>&1)"
compile_code=$?
if printf '%s' "$compile_out" | grep -Eq '"(failed|compilationFailed)"[[:space:]]*:[[:space:]]*true'; then
    {
        echo "4.Domain 변경 뒤 컴파일 오류가 있습니다."
        printf '%s\n' "$compile_out" | grep -E '"message"|"file"|"line"'
        echo "$fail_note"
    } >&2
    exit 2
fi
if [ $compile_code -ne 0 ]; then
    {
        echo "4.Domain 변경을 확인하려 했지만 unity recompile이 실패했습니다(Unity Editor가 열려 있는지 확인)."
        printf '%s\n' "$compile_out"
    } >&2
    exit 2
fi

# 2. EditMode 테스트를 모두 돌린다.
#    모두 통과하면 테스트마다 {"fullName", "status", ...}가 담긴 JSON 배열이 나오고,
#    하나라도 실패하면 "Tests Failed: N of M tests failed: 이름, ..." 오류만 나온다(실패 이유는 없다).
test_out="$(unity command test run --mode editor --result-only "${cli_flags[@]}" 2>&1)"
test_code=$?

# 3. 성공 응답이면 통과·건너뜀이 아닌 결과가 없는지만 확인한다.
if [ $test_code -eq 0 ] && printf '%s' "$test_out" | grep -q '"fullName"'; then
    if printf '%s' "$test_out" | grep -E '"status"[[:space:]]*:' | grep -Evq '"(Passed|Skipped|Ignored|Inconclusive)"'; then
        {
            echo "4.Domain 변경 뒤 EditMode 테스트 결과에 통과하지 않은 테스트가 있습니다."
            printf '%s\n' "$test_out"
            echo "$fail_note"
        } >&2
        exit 2
    fi
    exit 0
fi

# 4. 실패 응답이 아니면 테스트를 돌리지 못한 것이다.
failed_count="$(printf '%s' "$test_out" | grep -Eo '[0-9]+ of [0-9]+ tests failed' | head -n 1 | grep -Eo '^[0-9]+')"
if [ -z "$failed_count" ]; then
    {
        echo "4.Domain 변경을 확인하려 했지만 EditMode 테스트를 돌리지 못했습니다."
        printf '%s\n' "$test_out"
    } >&2
    exit 2
fi

# 5. 실패 이유를 알아내려고 테스트를 리플렉션으로 다시 불러 「이름<TAB>종류<TAB>메시지」 줄을 받는다.
#    결과는 JSON 문자열이라 앞뒤 따옴표를 떼고 \t, \n, \" 를 되돌린다.
eval_out="$(unity command script eval --file .claude/hooks/editmode-failures.cs --timeout 300 --result-only "${cli_flags[@]}" 2>&1)"
eval_code=$?
lines="$(printf '%s' "$eval_out" | sed -e 's/^"//' -e 's/"$//' -e 's/[\]t/\t/g' -e 's/[\]n/\n/g' -e 's/[\]"/"/g' | grep -v '^$')"

if [ $eval_code -ne 0 ] || printf '%s\n' "$lines" | grep -q '^ERROR'; then
    {
        echo "4.Domain 변경 뒤 EditMode 테스트 ${failed_count}개가 실패했지만 실패 이유를 읽지 못했습니다."
        printf '%s\n' "$test_out"
        printf '%s\n' "$eval_out"
        echo "$fail_note"
    } >&2
    exit 2
fi

other="$(printf '%s\n' "$lines" | awk -F'\t' '$2 == "Other" { print "- " $1 ": " $3 }')"
classified_count="$(printf '%s\n' "$lines" | awk -F'\t' 'NF >= 2' | wc -l | tr -d ' ')"

# 6. 「구현이 없어서」가 아닌 이유로 실패한 테스트가 있으면 막는다.
if [ -n "$other" ]; then
    {
        echo "4.Domain 변경 뒤 EditMode 테스트가 실패했습니다."
        printf '%s\n' "$other"
        echo "$fail_note"
    } >&2
    exit 2
fi

# 7. 실패 수와 분류한 수가 다르면(리플렉션으로는 통과) 실제 실패 목록을 보여 주고 막는다.
if [ "$classified_count" -lt "$failed_count" ]; then
    {
        echo "4.Domain 변경 뒤 EditMode 테스트 ${failed_count}개가 실패했지만, 그중 ${classified_count}개만 「구현이 없어서」로 확인했습니다."
        printf '%s\n' "$test_out"
        echo "$fail_note"
    } >&2
    exit 2
fi

# 8. 실패가 모두 NotImplementedException 때문이면 tdd-red 단계로 보고 막지 않는다.
echo "EditMode 테스트 ${failed_count}개가 「구현이 없어서」(NotImplementedException) 실패합니다. tdd-red 단계로 보고 막지 않습니다."
exit 0
