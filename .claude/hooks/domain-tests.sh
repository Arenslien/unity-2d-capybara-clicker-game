#!/usr/bin/env bash
# Stop 훅: 커밋하지 않은 4.Domain 변경이 있으면 컴파일하고 EditMode 테스트를 돌린다.
# 컴파일 오류나 실패한 테스트가 있으면 종료 코드 2로 Claude를 멈추지 못하게 한다.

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

# 1. 열려 있는 Unity Editor에서 스크립트를 다시 컴파일한다.
compile_out="$(unity recompile --json --no-banner --non-interactive 2>&1)"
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

# 2. EditMode 테스트를 돌린다. tsv 열: 이름, 결과, 시간, 메시지, 스택.
test_out="$(unity command test run --mode editor --format tsv --no-header --no-banner --non-interactive 2>&1)"
test_code=$?

# 3. 통과·건너뜀이 아닌 테스트를 「이름: 메시지」로 모은다.
failed="$(printf '%s\n' "$test_out" | awk -F'\t' 'NF >= 2 && $2 != "Passed" && $2 != "Skipped" && $2 != "Ignored" && $2 != "Inconclusive" { print "- " $1 " [" $2 "]: " $4 }')"

if [ -n "$failed" ]; then
    {
        echo "4.Domain 변경 뒤 EditMode 테스트가 실패했습니다."
        printf '%s\n' "$failed"
        echo "$fail_note"
    } >&2
    exit 2
fi
if [ $test_code -ne 0 ] || ! printf '%s\n' "$test_out" | grep -q $'\tPassed\t'; then
    {
        echo "4.Domain 변경을 확인하려 했지만 EditMode 테스트를 돌리지 못했습니다."
        printf '%s\n' "$test_out"
    } >&2
    exit 2
fi

# 모두 통과했다.
exit 0
