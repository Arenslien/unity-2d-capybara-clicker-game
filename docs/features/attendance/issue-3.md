# 이슈 3. 받을 보상 알림: 자동 팝업과 RedDot

- 기준 문서: `issues.md`(이슈 3), `prd.md`
- 상태: 시나리오 확정

## 정한 것

- 선행 결정: 이슈 3에 걸린 TODO ADR은 없다. ADR-5(자동 팝업 표시 조건)는 정해져 있다. 시그니처를 바꾸는 TODO가 없어 그대로 진행한다.
- PRD·이슈에서 그대로 가져온 이름: `UI_AttendanceButton`, `CanClaimToday`, `OnAttendanceChanged`, `RedDot`, `UI_AttendancePopup.Open`.
- 이 이슈에서 새로 정한 이름: `UI_AttendanceButton`의 `_redDot`, `Refresh(IReadOnlyAttendance attendance)`(private).
- 이 이슈는 새 타입이 없다. 고치는 것은 `UI_AttendanceButton` 하나이고, 매니저·UseCase·Domain·Repository는 고치지 않는다.
- `RedDot`은 `AttendanceManager.CanClaimToday`로 켜고 끈다. `OnAttendanceChanged`로 넘어오는 `IReadOnlyAttendance`에는 오늘 날짜가 없어 판단할 수 없고, 이벤트는 "다시 읽을 때"를 알리는 신호로만 쓴다(`attendance` 인자는 쓰지 않는다).
- `Start`의 순서: 구독 → `Refresh`(RedDot 초기값) → `CanClaimToday`이면 `_popup.Open()`. 자동 팝업은 `Start`에서 한 번만 판단한다(켜 둔 채 날짜가 바뀌는 경우는 이슈 5).
- 이슈 2에서 화면 연결을 마치지 않은 `UI_AttendancePopup`의 `Refresh`·`OnClaimClicked`·`OnDestroy`·`UI_AttendanceSlot.SetState` stub은 이 이슈에서 채우지 않는다. 자동 팝업과 「팝업에서 보상을 받으면 RedDot이 꺼진다」를 Play로 확인하려면 이 화면 연결이 먼저 되어 있어야 한다(화면 연결 단계에서 함께 처리한다).
- 씬 연결(`UI_AttendanceButton`의 `_redDot` 참조, HUD 프리팹의 `RedDot` 자식 사용)은 Unity Editor에서 한다.

### EditMode 확인 대상 판단

- 이슈 3의 완료 조건은 모두 「Play로 확인」이다.
- 새로 생기는 로직은 `UI_AttendanceButton.Start`의 `if (CanClaimToday) Open()`과 `_redDot.SetActive(CanClaimToday)` 두 줄이다. 둘 다 MonoBehaviour·`GameObject`가 있어야 확인되고, 판단 자체(`CanClaimToday`)는 이슈 2의 `AttendanceManagerTests`가 이미 확인한다(오늘 받기 전 `true`, 받은 뒤 `false`, 날짜가 바뀌면 `true`).
- 두 줄을 순수 로직으로 따로 뽑으면 한 줄짜리 조건을 감싸는 과도한 추상화가 되므로 뽑지 않는다.
- 따라서 `editmode_conditions`는 0, 시나리오는 0개다. 억지로 만들지 않는다.

## 시그니처

#### `Assets/02.Scripts/UI/Attendance/UI_AttendanceButton.cs` (고침)

`public class UI_AttendanceButton : MonoBehaviour` — 이슈 1의 팝업 열기에 자동 팝업과 `RedDot`을 더한다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 필드 | `[SerializeField] private GameObject _redDot` | — |
| Unity 메서드 | `private void Start()` | 이슈 1의 버튼 연결에 더해 `AttendanceManager.OnAttendanceChanged`를 구독하고, `Refresh`로 `RedDot` 초기값을 정한 뒤, `CanClaimToday`이면 `_popup.Open()`을 부른다 |
| Unity 메서드 | `private void OnDestroy()` | 버튼 연결과 이벤트 구독을 해제한다. `AttendanceManager`가 이미 없어도 예외를 던지지 않는다 |
| 메서드 | `private void Refresh(IReadOnlyAttendance attendance)` | `_redDot`을 `AttendanceManager.Instance.CanClaimToday`로 켜고 끈다(`attendance` 인자는 이벤트 시그니처에 맞추려고 받고 쓰지 않는다) |

#### 테스트 파일

없음. 이 이슈의 변경은 UI(MonoBehaviour)뿐이라 EditMode로 확인하지 않는다. `CanClaimToday` 판단은 `Assets/02.Scripts/Tests/Editor/AttendanceManagerTests.cs`가 이미 맡는다.

## 테스트 시나리오

EditMode 완료 조건이 없고 시그니처에도 EditMode로 확인할 멤버가 없어 시나리오는 없다(0개).

### 정상

없음

### 경계

없음

### 예외

없음

### 완료 조건 대조

| EditMode 완료 조건 | 맡는 시나리오 |
| --- | --- |
| 없음(issues.md 이슈 3의 완료 조건은 모두 「Play로 확인」) | — |

## Play로 확인

- [ ] Given 오늘 받지 않은 계정으로, When `GameScene`에 들어오면, Then 팝업이 자동으로 나타나고 `RedDot`이 켜져 있다.
- [ ] Given 자동으로 뜬 팝업을 받지 않고 닫았을 때, When Play를 다시 시작해 `GameScene`에 다시 들어오면, Then 팝업이 다시 자동으로 나타난다.
- [ ] Given 오늘 이미 받은 계정으로, When `GameScene`에 들어오면, Then 팝업이 자동으로 나타나지 않고 `RedDot`이 꺼져 있다.
- [ ] Given `RedDot`이 켜진 상태에서, When 팝업에서 보상을 받으면, Then 팝업을 닫지 않아도 `RedDot`이 바로 꺼진다.
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

## 자율 루프 STOP (해결됨: 사람이 excalidraw를 둔 채 진행하라고 지시)

- 일시: 2026-12-08
- 단계: 사전 점검(0단계)
- 이유: 이슈 3을 시작하기 직전에 `git status --porcelain`이 비어 있지 않음(커밋하지 않은 `docs/harness-flow.excalidraw`가 untracked로 남아 있음. 이번 루프가 만든 파일이 아님)
- 마지막 JSON: 없음(서브에이전트를 띄우기 전에 멈춤)
- 다음에 할 일: 사람이 정할 것. `docs/harness-flow.excalidraw`를 커밋하거나 치운 뒤 `/tdd-auto-loop 3-5`로 다시 돌린다. 참고로 이슈 3은 완료 조건이 모두 「Play로 확인」이라 EditMode 시나리오가 없을 가능성이 높고, 이슈 2의 `UI_AttendancePopup`·`UI_AttendanceSlot` stub(`NotImplementedException`)이 아직 채워지지 않았으므로 화면 연결을 먼저 하는 편이 낫다.

| 단계 | 결과 |
| --- | --- |
| 사전 점검 | STOP(작업 트리가 깨끗하지 않음) |
| 시나리오 | 돌리지 않음 |
| Red | 돌리지 않음 |
| Green | 돌리지 않음 |
| 검증 | 돌리지 않음 |
| Refactor | 돌리지 않음 |
| 커밋 | 하지 않음 |

## 자율 루프 결과

### 이슈 3. 받을 보상 알림: 자동 팝업과 RedDot — 완료(문서만, 구현은 화면 연결 단계로)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | EditMode 완료 조건 0개, 시나리오 0개, Play 조건 5개 |
| Red | 건너뜀 | EditMode 완료 조건 없음 |
| Green | 건너뜀 | EditMode 완료 조건 없음 |
| 검증 | OK | EditMode 조건 없음, Play 확인 5개(코드 준비 0개) |
| Refactor | 건너뜀 | 이번 이슈에서 바뀐 코드 없음 |
| 커밋 | OK | 이 커밋(문서만) |

#### Play로 확인 (사람이 볼 것)

- [ ] Given 오늘 받지 않은 계정으로, When `GameScene`에 들어오면, Then 팝업이 자동으로 나타나고 `RedDot`이 켜져 있다.
  - 할 일: 오늘 받지 않은 계정으로 로그인해 SampleScene에 들어간다.
  - 보여야 할 것: 팝업이 자동으로 뜨고 HUD의 RedDot이 켜져 있다.
  - 코드 준비: 화면 연결 필요 (`UI_AttendanceButton.Start`에 `CanClaimToday` 확인과 `Open` 호출이 없고 `_redDot` 필드가 없음. `UI_AttendancePopup.Refresh`·`OnClaimClicked`, `UI_AttendanceSlot.SetState`는 stub)
- [ ] Given 자동으로 뜬 팝업을 받지 않고 닫았을 때, When Play를 다시 시작해 `GameScene`에 다시 들어오면, Then 팝업이 다시 자동으로 나타난다.
  - 할 일: 자동으로 뜬 팝업을 받지 않고 닫은 뒤 Play를 멈췄다가 다시 시작한다.
  - 보여야 할 것: 팝업이 다시 자동으로 뜬다.
  - 코드 준비: 화면 연결 필요 (`CanClaimToday`는 `AttendanceManager.cs:21`에 있음)
- [ ] Given 오늘 이미 받은 계정으로, When `GameScene`에 들어오면, Then 팝업이 자동으로 나타나지 않고 `RedDot`이 꺼져 있다.
  - 할 일: 오늘 이미 받은 계정으로 SampleScene에 들어간다.
  - 보여야 할 것: 팝업이 뜨지 않고 RedDot이 꺼져 있다.
  - 코드 준비: 화면 연결 필요 (RedDot을 끄는 코드와 `_redDot` 연결이 없음, HUD.prefab:544의 RedDot은 스크립트에 연결되지 않음)
- [ ] Given `RedDot`이 켜진 상태에서, When 팝업에서 보상을 받으면, Then 팝업을 닫지 않아도 `RedDot`이 바로 꺼진다.
  - 할 일: RedDot이 켜진 상태에서 팝업의 ClaimButton을 누른다.
  - 보여야 할 것: 팝업이 열린 채로 RedDot이 바로 꺼진다.
  - 코드 준비: 화면 연결 필요 (`UI_AttendanceButton`에 `OnAttendanceChanged` 구독이 없음. 매니저 쪽 발행은 `AttendanceManager.cs:84`에 있음)
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.
  - 할 일: 이슈 3 코드를 쓴 뒤 컴파일하고 Console을 연다.
  - 보여야 할 것: 컴파일 오류 없음
  - 코드 준비: 화면 연결 필요 (이슈 3 코드가 아직 없음)
