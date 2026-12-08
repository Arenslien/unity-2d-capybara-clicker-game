---
name: tdd-auto-loop
description: 이슈 번호(또는 2-5 같은 범위)를 받아 CLAUDE.md의 「TDD 이슈 사이클」을 시나리오 → Red → Green → 완료 조건 검증 → Refactor → 커밋 순서로 사람에게 묻지 않고 끝까지 돌린다. 단계마다 서브에이전트를 따로 띄우고 결과는 정해진 JSON으로만 받으며, 모호하면 추측하지 않고 STOP해 issue-{N}.md에 이유를 남긴다. 화면 연결과 Play 확인은 하지 않고 사람이 볼 목록으로 남긴다. "/tdd-auto-loop 2", "/tdd-auto-loop 2-5", "자율 루프", "이슈 자동으로 끝까지"처럼 쓴다.
argument-hint: <이슈 번호 | 시작-끝>
---

# TDD 자율 루프 (tdd-auto-loop)

`CLAUDE.md`의 「TDD 이슈 사이클」을 한 이슈씩 **사람에게 묻지 않고** 끝까지 돌린다. 사람이 이 Skill을 부른 것이 사이클 전체(구현과 커밋 포함)를 진행하라는 허락이다. 그래서 사이클의 "단계마다 사람이 결과를 본다"와 하위 Skill의 승인 멈춤은 이 Skill 안에서 스스로 통과한다. 대신 모호하거나 조건이 어긋나면 추측하지 않고 **STOP**한다.

입력: `$ARGUMENTS`
- `2` → 이슈 2만
- `2-5` → 이슈 2, 3, 4, 5를 차례로. 한 이슈가 STOP이면 거기서 멈추고 뒤 이슈는 돌리지 않는다.
- `attendance 2`처럼 기능 이름을 앞에 주면 그 기능을 쓴다.

## 진행 순서

| 단계 | 하는 일 | 실행 |
| --- | --- | --- |
| 0. 사전 점검 | 이슈·완료 조건·작업 트리·Unity Editor 확인 | 이 세션 |
| 1. 시나리오 | `/test-scenarios N` | 서브에이전트(general-purpose) |
| 2. Red | `/tdd-red N` | 서브에이전트(general-purpose) |
| 3. Green | `/tdd-green N` | 서브에이전트(general-purpose), 최대 3번 |
| 4. 완료 조건 검증 | 완료 조건 검증 | 서브에이전트(`ac-verifier`) |
| 5. Refactor | `/tdd-refactor N` | 서브에이전트(general-purpose) |
| 6. 커밋 | 이번 이슈 파일만 커밋 | 이 세션 |

- 사이클의 4단계(화면 연결과 Play 확인)는 하지 않는다. 「Play로 확인」 완료 조건은 끝날 때 사람이 볼 목록으로 남긴다.
- EditMode로 확인할 완료 조건이 없는 이슈는 Red와 Green을 건너뛴다(시나리오 단계의 `editmode_conditions`가 0일 때). 그 이슈의 완료 조건은 모두 「Play로 확인」 목록에 남는다.
- 서브에이전트는 Agent 도구(Task 도구)로 띄운다. Unity Editor 하나를 함께 쓰므로 **한 번에 하나씩** 띄우고, 끝날 때까지 기다린다(`run_in_background: false`).

## 나누어 실행하기

- **이 세션은 코드 본문을 직접 보지 않는다.** `.cs` 파일을 Read하지 않고, `git diff`로 코드 내용을 보지 않는다. 이 세션이 보는 것은 서브에이전트의 JSON, `git status --porcelain`, `issues.md`·`issue-{N}.md` 같은 문서뿐이다.
- 코드를 읽고 쓰는 일은 서브에이전트만 한다.
- 완료 조건 검증은 반드시 `ac-verifier` 에이전트로 하고, Green을 한 서브에이전트에게 맡기지 않는다(SendMessage로 Green 에이전트를 이어 쓰지 않는다).
- 서브에이전트는 끝날 때 정해진 JSON 한 블록만 돌려준다.

## 자율 모드 문구

모든 서브에이전트 요청의 **맨 끝에** 아래 문구를 그대로 붙인다.

```
[자율 모드]
- 하위 Skill의 사람 승인(시그니처 승인, 시나리오 승인, 고칠 목록 승인 등)은 스스로 통과한다.
- 묻지 마라. 모호하면 STOP, 추측 금지. STOP이면 status를 "STOP"으로, stop_reason에 이유를 한 문장으로 적는다.
- 출력은 정해진 JSON 한 블록만, 그 밖의 글은 쓰지 않는다.
```

## 다시 하기

- **Green만** 최대 3번 띄운다. `status`가 `"RETRY"`이면 다음 번호(`attempt`)로 새 서브에이전트를 띄운다. 3번째도 `"RETRY"`면 STOP(3번 실패)이다. `"STOP"`이면 다시 하지 않고 바로 STOP이다.
- **다른 단계**는 돌려받은 글이 JSON 한 블록이 아니거나, 아래 모양의 키가 빠졌거나 타입이 틀리면 **1번** 다시 띄운다. 또 틀리면 STOP(JSON 모양 오류)이다.
- Green의 JSON 모양이 틀린 것도 Green 3번 안에 센다.

## 단계별 요청과 JSON

JSON 모양은 바꾸지 않는다. 아래 값은 예시다. 모든 JSON에 `step`, `status`, `issue`, `changed_files`, `stop_reason`이 있다. `status`는 `"OK"` 또는 `"STOP"`(Green만 `"RETRY"`도 있음)이고, `stop_reason`은 OK면 `null`이다. `changed_files`는 그 단계에서 만들거나 고친 파일의 저장소 기준 경로다(`.meta` 포함).

### 1. 시나리오

요청에 넣을 것: 기능 이름과 이슈 번호, `.claude/skills/test-scenarios/SKILL.md`를 읽고(또는 Skill 도구로 `test-scenarios`를 불러) 그대로 따를 것, 승인 멈춤 두 곳은 스스로 통과하고 상태를 "시나리오 확정"으로 둘 것, 이미 있는 코드가 그대로 만족해 Red에서 처음부터 통과할 시나리오는 줄 끝에 `(이미 동작)`을 붙일 것, 테스트 코드와 구현 코드는 쓰지 않을 것.

```json
{
  "step": "scenario",
  "status": "OK",
  "issue": 2,
  "feature": "attendance",
  "issue_doc": "docs/features/attendance/issue-2.md",
  "editmode_conditions": 3,
  "scenario_count": 14,
  "already_working": ["[정상] Attendance.CanClaim — 오늘 아직 받지 않았으면 true다"],
  "play_conditions": ["Given 팝업이 열려 있을 때, When ClaimButton을 누르면, Then 오늘 칸에 체크가 켜진다."],
  "changed_files": ["docs/features/attendance/issue-2.md"],
  "stop_reason": null
}
```

STOP 조건:
- 시그니처나 시나리오를 정하는 데 필요한 결정이 문서(`issues.md`, `prd.md`, `spec-fixed.md`)에 없다
- `editmode_conditions`가 1 이상인데 `scenario_count`가 5보다 적다
- EditMode 완료 조건 가운데 맡는 시나리오가 없는 것이 있다

### 2. Red

`editmode_conditions`가 0이면 건너뛰고 결과를 `[Red] 건너뜀(EditMode 완료 조건 없음)`으로 적는다.

요청에 넣을 것: 기능 이름과 이슈 번호, `.claude/skills/tdd-red/SKILL.md`를 읽고 따를 것, 시나리오 단계의 `already_working` 목록, 아래 실패 분류로 셀 것. tdd-red는 `NotImplementedException`만 정상으로 보지만, 자율 루프에서는 「있는 코드가 아직 그 일을 하지 않아서」도 정상으로 본다.

실패 이유는 새 테스트마다 하나로 나눠 센다.
- `fail_not_implemented`: 구현이 없어서(stub의 `NotImplementedException`)
- `fail_behavior_missing`: 있는 코드가 아직 그 일을 하지 않아서(실행은 되지만 기대값과 다른 Assert 실패, 기대한 예외가 나지 않음)
- `fail_other`: 그 밖. 컴파일 오류, 테스트 준비(Arrange) 코드에서 난 예외, 잘못된 Assert(테스트가 시나리오와 다른 것을 확인함)

```json
{
  "step": "red",
  "status": "OK",
  "issue": 2,
  "tests_added": 14,
  "fail_not_implemented": 11,
  "fail_behavior_missing": 2,
  "fail_other": 0,
  "passed_already_working": 1,
  "passed_unmarked": 0,
  "other_failures": [],
  "unmarked_passes": [],
  "changed_files": [
    "Assets/02.Scripts/Tests/Editor/AttendanceClaimTests.cs",
    "Assets/02.Scripts/Tests/Editor/AttendanceClaimTests.cs.meta"
  ],
  "stop_reason": null
}
```

STOP 조건:
- `fail_other`가 1 이상이다(`other_failures`에 테스트 이름과 이유)
- `passed_unmarked`가 1 이상이다. `(이미 동작)`으로 표시하지 않았는데 처음부터 통과한 테스트가 있다(`unmarked_passes`에 이름)
- 시그니처가 모자라거나 시나리오를 테스트로 옮길 수 없다(tdd-red의 멈춤)
- `tests_added`가 시나리오 단계의 `scenario_count`와 다르다

### 3. Green

`editmode_conditions`가 0이면 건너뛰고 `[Green] 건너뜀(EditMode 완료 조건 없음)`으로 적는다.

요청에 넣을 것: 기능 이름과 이슈 번호, 몇 번째 시도인지(`attempt`), `.claude/skills/tdd-green/SKILL.md`를 읽고 따를 것, 테스트 파일을 고치지 말 것, 앞 시도가 있었으면 그 JSON의 `remaining_failures`와 `stop_reason`. tdd-green의 "5번 고쳐도 실패하면 멈춤"에 걸리면 `status`를 `"RETRY"`로 돌려준다.

```json
{
  "step": "green",
  "status": "OK",
  "issue": 2,
  "attempt": 1,
  "failing_before": 13,
  "failing_after": 0,
  "total_passed": 63,
  "test_files_modified": false,
  "remaining_failures": [],
  "unchecked_scenarios": [],
  "changed_files": [
    "Assets/02.Scripts/Outgame/Attendance/3.Manager/AttendanceManager.cs",
    "docs/features/attendance/issue-2.md"
  ],
  "stop_reason": null
}
```

- `"OK"`: 이번 이슈 테스트가 모두 통과하고, 통과하던 테스트도 그대로다(`failing_after`가 0).
- `"RETRY"`: 아직 실패가 남았다(`remaining_failures`에 이름과 마지막 메시지).
- `"STOP"`: 테스트를 고쳐야만 통과할 수 있다, 또는 시그니처를 바꿔야 한다.

STOP 조건:
- 3번 띄워도 `"OK"`가 아니다(3번 실패)
- `"STOP"`을 돌려준다(테스트나 시그니처를 고쳐야 통과)
- `test_files_modified`가 `true`다

### 4. 완료 조건 검증

`ac-verifier` 에이전트로 띄운다. Green 서브에이전트와 다른 새 에이전트다.

요청에 넣을 것: 기능 이름과 이슈 번호, 화면 연결(사이클 4단계)은 하지 않았으므로 「Play로 확인」 조건은 판정하지 말고 Play에서 볼 것만 적을 것, 그리고 아래 JSON으로만 답할 것(ac-verifier의 기본 출력 형식 대신).

```json
{
  "step": "verify",
  "status": "OK",
  "issue": 2,
  "conditions": [
    {
      "condition": "Given 오늘 아직 받지 않았을 때, When TryClaim을 부르면, Then true를 돌려주고 재화가 늘어난다.",
      "kind": "editmode",
      "verdict": "met",
      "evidence": "AttendanceClaimTests.TryClaim_오늘_받지_않았으면_true를_돌려준다, AttendanceManager.cs:41",
      "missing": null
    }
  ],
  "play_checks": [
    {
      "condition": "Given 팝업이 열려 있을 때, When ClaimButton을 누르면, Then 오늘 칸에 체크가 켜진다.",
      "do": "GameScene Play → HUD 출석 버튼 → 보상 수령 버튼",
      "expect": "오늘 칸에 체크가 켜지고 상단 재화가 늘어난다",
      "code_ready": true
    }
  ],
  "suggested_tests": [],
  "changed_files": [],
  "stop_reason": null
}
```

- `kind`는 `"editmode"` 또는 `"play"`, `verdict`는 `"met"`·`"partial"`·`"unmet"` 가운데 하나다(play는 판정하지 않으므로 `"met"`을 쓰지 않고 `play_checks`로만 보낸다).
- `suggested_tests`에는 빠진 곳마다 테스트 이름과 Given·When·Then을 적는다.

STOP 조건:
- `kind`가 `"editmode"`인 조건 가운데 `verdict`가 `"partial"`이나 `"unmet"`인 것이 있다(완료 조건 미충족). 사이클은 "2단계로 돌아가 실패하는 테스트부터 더한다"지만, 자율 루프는 돌아가지 않고 STOP한 뒤 `suggested_tests`를 STOP 절에 남긴다.
- 가짜 구현(기대값만 돌려주는 코드)을 찾았다

### 5. Refactor

요청에 넣을 것: 기능 이름과 이슈 번호, `.claude/skills/tdd-refactor/SKILL.md`를 읽고 따를 것, 고칠 목록 승인은 스스로 통과하되 목록은 원칙(새 기능 없음, 테스트·씬·프리팹·에셋 손대지 않음, 이번 이슈 파일 밖 손대지 않음)에 맞는 것만 넣을 것, 대상 파일은 `git status`의 커밋하지 않은 변경에서 찾을 것(이번 이슈는 아직 커밋 전이다), 커밋하지 말 것.

```json
{
  "step": "refactor",
  "status": "OK",
  "issue": 2,
  "tests_before": 63,
  "tests_after": 63,
  "applied": [
    {
      "item": "[중복] AttendanceManager.cs:52 — 저장과 알림이 두 곳에서 되풀이됨",
      "before": "TryClaim과 ResetCycle이 각각 Save 후 OnAttendanceChanged 호출",
      "after": "private SaveAndNotify() 하나로 모음"
    }
  ],
  "reverted": [],
  "skipped": [],
  "lint_ok": true,
  "changed_files": ["Assets/02.Scripts/Outgame/Attendance/3.Manager/AttendanceManager.cs"],
  "stop_reason": null
}
```

- 고칠 것이 없으면 `applied`를 빈 배열로 두고 `"OK"`다.

STOP 조건:
- `tests_after`가 `tests_before`와 다르거나, 끝난 뒤 실패하는 테스트가 있다(리팩터 뒤 테스트가 깨짐)
- `lint_ok`가 `false`다
- 시작할 때 테스트가 이미 실패한다

## 과정

### 0단계. 사전 점검 — 막히면 STOP

1. `$ARGUMENTS`를 이슈 번호 목록으로 바꾼다. 비었거나 숫자·범위가 아니면 STOP이다(이슈가 정해지지 않았으므로 STOP 절을 쓸 곳이 없다. 이유만 알리고 끝낸다).
2. `docs/features/*/issues.md`에서 기능을 찾는다. 기능이 여럿인데 `$ARGUMENTS`에 기능 이름이 없으면 STOP이다.
3. 이슈마다, 그 이슈를 시작하기 직전에 다음을 확인한다.
   - `issues.md`에 「이슈 {N}」 절과 완료 조건(Given-When-Then)이 있다
   - `git status --porcelain`이 비어 있다(커밋하지 않은 변경이 없다)
   - Unity Editor가 이 프로젝트로 열려 있고 컴파일 중이 아니다(Unity Editor MCP `editor_status`)
4. 하나라도 어긋나면 그 이슈에서 STOP이다.

### 1~5단계. 이슈 하나 돌리기

위 「단계별 요청과 JSON」 순서대로 서브에이전트를 띄운다. 단계가 끝날 때마다 진행을 한 줄로 쓴다.

```
[이슈 2] [시나리오] OK (시나리오 14개, 이미 동작 1개)
[이슈 2] [Red] OK (실패 13개: 구현 없음 11, 동작 없음 2)
[이슈 2] [Green] OK (2번째 시도)
[이슈 2] [검증] OK (EditMode 3/3 충족, Play 확인 2개)
[이슈 2] [Refactor] OK (2개 고침)
[이슈 2] [커밋] OK (a1b2c3d)
```

STOP이면 `[이슈 2] [Green] STOP(3번 실패)`처럼 쓰고 아래 「STOP 처리」로 간다.

각 단계의 JSON은 다음 단계 요청과 끝의 보고에 쓰도록 이 세션에 들고 있는다.

### 6단계. 커밋

1. `issue-{N}.md` 끝에 「자율 루프 결과」 절을 더한다(모양은 아래 「끝날 때」의 표와 Play 목록).
2. `git status --porcelain`으로 바뀐 파일을 본다.
3. 단계별 JSON의 `changed_files`를 모두 합친 목록과, 그 파일의 `.meta`, 새로 생긴 폴더의 `.meta`, `issue-{N}.md`만 `git add`한다. `git add -A`나 `git add .`은 쓰지 않는다.
4. 목록에 없는데 바뀐 파일(Unity가 스스로 고친 설정 파일 등)은 add하지 않고 보고에 남긴다.
5. 메시지는 `feat: {기능 한국어 이름} 이슈 {N} {이슈 제목 요약}` 꼴로 커밋한다(예: `feat: 출석 이슈 2 오늘 출석 보상 수령과 저장`). 끝에 시스템이 정한 Co-Authored-By 줄을 붙인다.
6. pre-commit(dotnet format)이나 commit-msg 훅이 막으면 STOP이다. `--no-verify`를 쓰지 않는다.
7. 브랜치를 새로 만들지 않고 main에 커밋한다. 푸시는 하지 않는다.

범위가 남았으면 다음 이슈의 0단계 3번부터 다시 한다.

## STOP 처리

1. `issue-{N}.md` 끝에 「자율 루프 STOP」 절을 더한다(파일이 아직 없으면 `docs/features/{기능}/issue-{N}.md`를 이 절만 담아 만든다).

   ```markdown
   ## 자율 루프 STOP

   - 일시: 2026-12-08
   - 단계: Green
   - 이유: 3번 띄워도 `AttendanceClaimTests.TryClaim_사이클이_끝났으면_false를_돌려준다`가 실패함
   - 마지막 JSON: (그 단계 JSON 한 블록)
   - 다음에 할 일: (검증 STOP이면 suggested_tests, 그 밖이면 사람이 정할 것)

   | 단계 | 결과 |
   | --- | --- |
   | 시나리오 | OK |
   | Red | OK |
   | Green | STOP(3번 실패) |
   ```

2. 사람에게 묻지 않고 끝낸다. 커밋하지 않고, 바뀐 파일은 작업 트리에 그대로 둔다(되돌리지 않는다).
3. 범위 실행이면 뒤 이슈는 돌리지 않는다.

## 끝날 때

이슈마다 다음을 남긴다(커밋한 이슈는 `issue-{N}.md`의 「자율 루프 결과」에도 같은 내용이 있다).

```markdown
### 이슈 2. 오늘 출석 보상 수령과 저장 — 완료(a1b2c3d)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 시나리오 14개, 이미 동작 1개 |
| Red | OK | 실패 13개(구현 없음 11, 동작 없음 2) |
| Green | OK | 2번째 시도에 통과, 전체 63개 통과 |
| 검증 | OK | EditMode 완료 조건 3/3 충족 |
| Refactor | OK | 2개 고침, 테스트 63개 유지 |
| 커밋 | OK | a1b2c3d |

#### Play로 확인 (사람이 볼 것)

- [ ] Given 팝업이 열려 있을 때, When ClaimButton을 누르면, Then 오늘 칸에 체크가 켜진다.
  - 할 일: GameScene Play → HUD 출석 버튼 → 보상 수령 버튼
  - 보여야 할 것: 오늘 칸에 체크가 켜지고 상단 재화가 늘어난다
  - 코드 준비: 됨 / 화면 연결 필요
```

- Play 목록은 검증 단계의 `play_checks`로 채운다. 검증까지 가지 못했으면 시나리오 단계의 `play_conditions`로 채운다.
- `code_ready`가 `false`인 것은 "화면 연결 필요"로 적는다. 사이클 4단계(화면 연결)는 사람이 따로 요청할 때 한다.
- 마지막에 범위 전체를 한 줄로 요약한다(예: `이슈 2~5 가운데 2·3 완료, 4에서 STOP(검증: EditMode 조건 1개 미충족), 5 돌리지 않음`). 커밋하지 않고 남긴 파일과 푸시하지 않았다는 것도 함께 알린다.
- 답변은 한국어로 쓴다.
