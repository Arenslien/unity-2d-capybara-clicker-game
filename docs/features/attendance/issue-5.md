# 이슈 5. 게임 실행 중 날짜 변경 실시간 반영

- 기준 문서: `issues.md`(이슈 5), `prd.md`(ADR-7, ADR-6)
- 상태: 시나리오 확정

## 정한 것

- 선행 결정: 이슈 5에 걸린 TODO ADR은 없다. ADR-7(실행 중 날짜 변경)은 정해져 있고, 날짜가 같으면 아무것도 하지 않고 다르면 `TryStartNewCycle` → 저장 → `OnDayChanged` 한 번 → `OnAttendanceChanged` 순서라고 적혀 있다.
- PRD·이슈에서 그대로 가져온 이름: `OnDayChanged`(ADR-6 이벤트 표), `OnApplicationFocus(true)`, `OnApplicationPause(false)`, `WaitForSecondsRealtime`, `KstCalendar.UntilNextMidnight`, `TryStartNewCycle`, `OnAttendanceChanged`, `UI_AttendanceButton`.
- 이 이슈에서 새로 정한 이름(문서에는 동작만 있고 이름이 없다): `AttendanceManager.RefreshDate()`, 들고 있는 날짜 필드 `_currentDate`, 코루틴 `WaitForNextMidnight()`, 타이머를 다시 거는 `RestartMidnightTimer()`. 사람이 정한 방향(날짜 재계산 로직을 public 메서드 하나로 뽑아 EditMode로 테스트하고, 코루틴·`OnApplicationFocus`는 Play로 확인)을 따른다.
- 완료 조건 EditMode 2개(`KstCalendar` 남은 시간, KST 날짜 변환)는 기존 `AttendanceTests`가 이미 확인한다(아래 대조 표). 그러나 이슈 설명의 새 동작(날짜가 바뀌었을 때만 사이클 처리·저장·이벤트 두 개, 같은 날이면 아무 일 없음, 앱 복귀 콜백이 둘 다 불려도 한 번)은 지금 EditMode 테스트가 없다. `RefreshDate()` 하나로 뽑아 새 시나리오로 적는다.
- `RefreshDate()`의 동작은 ADR-7을 따른다. 문서에 없어 내가 판단한 곳은 세 가지다.
  - 저장은 `TryStartNewCycle`이 `true`일 때만 한다(이슈 4의 `Initialize`와 같은 규칙). 사이클이 이어지는 날 바뀜에서는 저장할 값이 바뀌지 않아 저장하지 않는다. `OnDayChanged`와 `OnAttendanceChanged`는 사이클이 이어져도 낸다(`CanClaimToday`가 바뀌어 `RedDot`과 팝업이 갱신되어야 하기 때문이다).
  - `Initialize`가 부르기 전에는(로그인하지 않아 `Awake`가 `Initialize` 없이 돌아온 경우 포함) `RefreshDate()`는 아무것도 하지 않고 `false`를 돌려준다. 저장소가 없어 `Save`에서 NullReferenceException이 나는 것을 막는다.
  - `RefreshDate()`는 코루틴을 만들지 않는 순수 로직이다. EditMode에서 코루틴을 시작하지 않아도 되고, 타이머는 Unity 메서드(`Start`, `OnApplicationFocus`, `OnApplicationPause`, 코루틴)가 `RefreshDate()`의 반환값을 보고 다시 건다.
- `ClaimAttendanceRewardUseCase.CanExecute`가 누르는 순간의 시계로 다시 확인한다는 동작은 이슈 2에서 이미 만족했다. `AttendanceManager.CanClaimToday`가 호출할 때마다 `Today`를 계산하고, UseCase의 `Execute`는 `CanExecute()`를 먼저 부른다. 기존 테스트가 이미 확인하므로 새 시나리오를 만들지 않는다.
- 이슈 2의 `Initialize`는 날짜를 따로 들지 않았다. 이 이슈에서 `Initialize`가 `_currentDate`를 오늘로 채우는 것은 `RefreshDate`의 전제이고, 아래 [경계] 시나리오(같은 날이면 `false`)가 확인한다. 기존 `Initialize` 테스트는 고치지 않는다.
- 가짜 저장소 `FakeAttendanceRepository`와 `FakeClock`(`AttendanceTestDoubles.cs`)은 그대로 쓴다.

## 시그니처

#### `Assets/02.Scripts/Outgame/Attendance/3.Manager/AttendanceManager.cs` (고침)

`AttendanceManager : SingletonBehaviour<AttendanceManager>` — 이슈 2·4의 멤버 위에 실행 중 날짜 변경 처리를 더한다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 필드 | `private DateTime _currentDate` | 매니저가 지금 알고 있는 KST 날짜. `Initialize`가 오늘 KST 날짜로 채운다 |
| 이벤트 | `event Action OnDayChanged` | 날짜가 바뀐 것을 알린다. `RefreshDate()`가 날짜 변경을 처리한 뒤 한 번 낸다. 구독자가 없어도 예외를 던지지 않는다 |
| 메서드 | `bool RefreshDate()` | 지금 시계의 KST 날짜가 `_currentDate`와 같으면 아무것도 하지 않고 `false`(저장·이벤트 없음). 다르면 `_currentDate`를 오늘로 바꾸고, `Attendance.TryStartNewCycle(오늘)`이 `true`일 때만 `repository.Save`를 한 번 부른 뒤, `OnDayChanged` 한 번 → `OnAttendanceChanged` 한 번을 내고 `true`를 돌려준다. `Initialize`가 불리기 전이면 `false`를 돌려주고 아무것도 하지 않는다 |
| Unity 메서드 | `private void Start()` | Play 전용. `RestartMidnightTimer()`로 다음 KST 자정 타이머를 건다 |
| Unity 메서드 | `private void OnApplicationFocus(bool hasFocus)` | Play 전용. `hasFocus`가 `true`일 때 `RefreshDate()`를 부르고, `true`가 돌아오면 `RestartMidnightTimer()`를 부른다 |
| Unity 메서드 | `private void OnApplicationPause(bool pauseStatus)` | Play 전용. `pauseStatus`가 `false`일 때 위와 같이 처리한다 |
| 코루틴 | `private IEnumerator WaitForNextMidnight()` | Play 전용. `KstCalendar.UntilNextMidnight(_clock.UtcNow)`만큼 `WaitForSecondsRealtime`으로 기다린 뒤 `RefreshDate()`를 부르고, 끝나면 다시 다음 자정을 기다린다 |
| 메서드 | `private void RestartMidnightTimer()` | Play 전용. 돌고 있는 타이머를 멈추고 `WaitForNextMidnight()`를 다시 시작한다 |

바뀌는 기존 코드: `Initialize` 본문에 `_currentDate = Today;` 한 줄(불러오기 전). 다른 멤버의 동작은 그대로다.

#### `Assets/02.Scripts/UI/Attendance/UI_AttendanceButton.cs` (고침, Play로 확인)

`UI_AttendanceButton : MonoBehaviour` — 이슈 3의 자동 팝업·`RedDot` 위에 `OnDayChanged` 구독을 더한다. 화면이 필요해 EditMode 테스트 대상이 아니다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| Unity 메서드 | `private void Start()` | 기존 동작에 더해 `AttendanceManager.OnDayChanged`를 구독한다 |
| Unity 메서드 | `private void OnDestroy()` | 구독을 해제한다. 매니저가 이미 없어도 예외를 던지지 않는다 |
| 메서드 | `private void OnDayChanged()` | `CanClaimToday`이면 팝업을 연다. 아니면 아무것도 하지 않는다 |

`ClaimAttendanceRewardUseCase`는 고치지 않는다(`CanExecute`가 이미 누르는 순간의 시계를 쓴다). `Attendance`·`KstCalendar`·저장소도 고치지 않는다.

#### 테스트 파일

| 파일 | 클래스 | 대상 | 새로 만듦 / 더함 |
| --- | --- | --- | --- |
| `Assets/02.Scripts/Tests/Editor/AttendanceManagerTests.cs` | `AttendanceManagerTests` | `AttendanceManager.RefreshDate`, `OnDayChanged` | 더함 |

- `ClaimAttendanceRewardUseCaseTests`, `AttendanceTests`는 고치거나 더하지 않는다(기존 테스트로 충족).
- 테스트 더블은 바꾸지 않는다. 날짜를 옮기려면 `FakeClock.UtcNow`를 바꾼다.

## 테스트 시나리오

날짜 표기는 `AttendanceManagerTests`와 같다. `N일`은 2026-12-N이고, 시계가 `N일`이면 `FakeClock`이 그날 UTC 00:00(KST 09:00)이다. 「사이클 `a`일·`k`칸·마지막 `b`일」은 가짜 저장소가 `Attendance(Day(a), k, Day(b))`를 돌려준다는 뜻이다. 시나리오의 이벤트 횟수는 `Initialize` 뒤에 `OnDayChanged`·`OnAttendanceChanged`를 구독해 센다. `RefreshDate`는 아직 구현이 없어 모든 시나리오가 Red에서 실패해야 하므로 `(이미 동작)`을 붙이지 않는다.

### 정상

- [x] [정상] AttendanceManager.RefreshDate — 사이클 1일·1칸·마지막 1일을 시계 1일에 `Initialize`한 뒤 시계를 2일(같은 사이클)로 옮기고 부르면 `true`를 돌려주고, `Get()`은 시작 1일·1칸·마지막 1일 그대로이며 `CanClaimToday`는 `true`이고 `Save`는 불리지 않고 `OnDayChanged`와 `OnAttendanceChanged`는 각각 한 번이다
- [x] [정상] AttendanceManager.RefreshDate — 사이클 1일·6칸·마지막 6일을 시계 7일에 `Initialize`한 뒤 시계를 8일(사이클이 끝난 첫날)로 옮기고 부르면 `true`를 돌려주고, `Get()`은 시작 8일·0칸·마지막 수령일 `null`이며 `CanClaimToday`는 `true`이고 `Save`는 정확히 한 번 불리며 저장한 값은 시작 8일·0칸·`null`이고, `OnAttendanceChanged`로 넘어온 상태는 시작 8일·0칸이다
- [x] [정상] AttendanceManager.RefreshDate — 위 상태(끝난 사이클이 8일에 새 사이클로 바뀜)에서 이벤트 순서는 `OnDayChanged` 다음 `OnAttendanceChanged`이고, 두 핸들러가 불리는 시점에 `Save`는 이미 한 번 불렸다(저장한 뒤 알린다)

### 경계

- [x] [경계] AttendanceManager.RefreshDate — 사이클 1일·1칸·마지막 1일을 시계 1일(KST 09:00)에 `Initialize`한 뒤 시계를 같은 KST 날의 UTC 2026-12-01 14:59:59.999(KST 23:59:59.999)로 옮기고 부르면 `false`를 돌려주고 `Save`·`OnDayChanged`·`OnAttendanceChanged`는 한 번도 불리지 않으며 `Get()`은 그대로다
- [x] [경계] AttendanceManager.RefreshDate — 사이클 1일·1칸·마지막 1일을 UTC 2026-12-01 14:59:59.999(KST 12-01 23:59:59.999)에 `Initialize`한 뒤 부르면 `false`이고 이벤트는 없다. 시계를 UTC 2026-12-01 15:00:00(KST 12-02 00:00)으로 옮기고 부르면 `true`이고 `OnDayChanged`는 한 번 나가며 `CanClaimToday`는 `true`다
- [x] [경계] AttendanceManager.RefreshDate — 날짜가 바뀐 뒤 부르면 `true`이고, 바로 이어서 한 번 더 부르면(앱 복귀 때 `OnApplicationFocus`와 `OnApplicationPause`가 모두 불리는 경우) `false`이며, 두 번 부른 뒤에도 `OnDayChanged`는 한 번, `OnAttendanceChanged`는 한 번, `Save` 횟수는 첫 호출 뒤와 같다 (사이클 1일·6칸·마지막 6일, 시계 7일 → 8일)
- [x] [경계] AttendanceManager.RefreshDate — 사이클 1일·3칸·마지막 6일을 시계 2일에 `Initialize`한 뒤 시계를 10일로 한 번에 옮기고(며칠을 건너뜀) 부르면 `true`이고 `OnDayChanged`는 한 번만 나가며 `Get()`은 시작 10일·0칸이고 `Save`는 한 번이다
- [x] [경계] AttendanceManager.RefreshDate — 사이클 1일·3칸·마지막 6일을 시계 6일에 `Initialize`한 뒤 시계를 7일(사이클 마지막 날)로 옮기고 부르면 `true`이고 `Get()`은 시작 1일·3칸·마지막 6일 그대로이며 `Save`는 불리지 않고 `CanClaimToday`는 `true`다(7일까지는 같은 사이클)
- [x] [경계] AttendanceManager.RefreshDate — 사이클 1일·7칸·마지막 7일(칸을 모두 받음)을 시계 7일에 `Initialize`한 뒤 `CanClaimToday`는 `false`이고, 시계를 8일로 옮기고 부르면 `true`이며 `Get()`은 시작 8일·0칸이고 `CanClaimToday`는 `true`이며 `Save`는 한 번이다

### 예외

- [x] [예외] AttendanceManager.RefreshDate — `Initialize`를 부르지 않은 매니저(`AddComponent`만 한 상태)에서 부르면 예외 없이 `false`를 돌려주고 `OnDayChanged`·`OnAttendanceChanged`는 나가지 않는다
- [x] [예외] AttendanceManager.RefreshDate — `OnDayChanged`와 `OnAttendanceChanged`에 구독자가 하나도 없을 때 날짜가 바뀐 상태(사이클 1일·1칸·마지막 1일, 시계 1일 → 2일)로 부르면 예외 없이 `true`를 돌려준다

### 완료 조건 대조

| EditMode 완료 조건 | 맡는 시나리오 |
| --- | --- |
| Given UTC 14:30(KST 23:30)일 때, When 다음 KST 자정까지 남은 시간을 구하면, Then 30분이다 | (기존 테스트로 충족) `AttendanceTests.다음_KST_자정까지_남은_시간을_계산한다` |
| Given UTC 14:59와 15:00일 때, When KST 날짜로 바꾸면, Then 각각 그날과 다음 날이다 | (기존 테스트로 충족) `AttendanceTests.KST_날짜는_UTC_15시에_바뀐다` |
| (이슈 설명 2항) 날짜가 바뀌었을 때만 `TryStartNewCycle` → 저장 → `OnDayChanged` 한 번 → `OnAttendanceChanged`를 낸다 | [정상] 사이클 이어짐 / [정상] 끝난 사이클 새로 시작 / [정상] 이벤트 순서·저장 뒤 알림 / [경계] 같은 날 `false` / [경계] KST 자정 직전·직후 / [경계] 연속 두 번 / [경계] 며칠 건너뜀 / [경계] 사이클 마지막 날 / [경계] 7칸 모두 받은 뒤 날짜 바뀜 |
| (이슈 설명 2항) 앱 복귀 콜백이 둘 다 불려도 한 번만 반영한다 | [경계] 날짜가 바뀐 뒤 연속 두 번 부름 |
| (이슈 설명 4항) `ClaimAttendanceRewardUseCase.CanExecute`는 누르는 순간의 시계로 다시 확인한다 | (기존 테스트로 충족) `ClaimAttendanceRewardUseCaseTests.날짜가_바뀐_뒤_다시_Execute하면_젬_10_젬_20_순서로_더한다`(시계를 다음 날로 옮기면 `Execute`의 `CanExecute`가 다시 `true`), `ClaimAttendanceRewardUseCaseTests.같은_날_Execute를_두_번_부르면_둘째는_false이고_젬_10은_한_번만_더한다`(같은 날 다시 누르면 보상이 두 번 더해지지 않음), `ClaimAttendanceRewardUseCaseTests.사이클이_끝났으면_CanExecute와_Execute가_모두_false이고_재화를_더하지_않는다`(시계 이동 뒤 `false`) |
| 시그니처에서 나옴(`Initialize` 전 호출, 구독자 없음) | [예외] `Initialize` 전 `RefreshDate` / [예외] 구독자 없음 |
| 코루틴 대기 시간 계산, `OnApplicationFocus`·`OnApplicationPause` 연결, `UI_AttendanceButton`의 `OnDayChanged` 구독 | EditMode로 부를 수 없는 Unity 콜백·화면 코드라 시나리오 없음. 아래 「Play로 확인」 |

## Play로 확인

- [ ] Given 오늘 받고 팝업을 닫은 채 게임이 켜져 있을 때, When KST 자정이 지나면, Then 팝업이 자동으로 뜨고 `RedDot`이 켜지며 다음 칸을 받을 수 있다.
- [ ] Given 오늘 받은 상태에서 다른 앱으로 전환했을 때, When OS 날짜를 다음 날로 바꾸고 게임으로 돌아오면, Then 팝업이 한 번만 뜨고 `OnDayChanged`도 한 번만 나간다(Console 로그로 확인).
- [ ] Given 같은 날 안에서, When 다른 앱으로 전환했다가 돌아오면, Then 아무 일도 일어나지 않는다.
- [ ] Given 어제 열어 둔 팝업에서 오늘 칸을 이미 받았을 때, When 날짜가 바뀌기 전 화면의 `ClaimButton`을 다시 누르려 해도, Then 보상이 두 번 더해지지 않는다.
- [ ] Given 사이클 마지막 날 밤에 게임이 켜져 있을 때, When KST 자정이 지나면, Then 새 사이클이 시작되어 모든 칸의 `Check`가 꺼지고 1칸에 `Highlight`가 켜진다.
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

## 자율 루프 결과

### 이슈 5. 게임 실행 중 날짜 변경 실시간 반영 — 완료(EditMode 범위, `UI_AttendanceButton`은 화면 연결 단계로)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 시나리오 11개(`RefreshDate`), 이미 동작 0개, 기존 테스트로 충족한 완료 조건 3개 |
| Red | OK | 실패 11개(구현 없음 11, 동작 없음 0) |
| Green | OK | 1번째 시도에 통과, 이슈 5 실패 11 → 0, 전체 117개 통과 |
| 검증 | OK | EditMode 조건 4/4 충족(기존 2 + `RefreshDate` 동작 + UseCase 시계 재확인), 가짜 구현 없음 |
| Refactor | OK | 2개 고침(`Initialize`의 날짜 읽기 한 번으로, 주석 보강), 테스트 117개 유지 |
| 커밋 | OK | 이 커밋 |

#### Play로 확인 (사람이 볼 것)

- [ ] Given 오늘 받고 팝업을 닫은 채 게임이 켜져 있을 때, When KST 자정이 지나면, Then 팝업이 자동으로 뜨고 `RedDot`이 켜지며 다음 칸을 받을 수 있다.
  - 할 일: 오늘 보상을 받고 팝업을 닫은 채 KST 자정을 넘긴다(OS 시계를 KST 23:59 근처로 맞춘 뒤 Play를 시작하면 대기가 짧다).
  - 보여야 할 것: 팝업이 자동으로 뜨고 RedDot이 켜지고 ClaimButton이 눌린다.
  - 코드 준비: 화면 연결 필요 (매니저의 자정 타이머와 `OnDayChanged`는 준비됐지만 `UI_AttendanceButton`에 `OnDayChanged`·`OnAttendanceChanged` 구독과 RedDot 필드가 없음)
- [ ] Given 오늘 받은 상태에서 다른 앱으로 전환했을 때, When OS 날짜를 다음 날로 바꾸고 게임으로 돌아오면, Then 팝업이 한 번만 뜨고 `OnDayChanged`도 한 번만 나간다(Console 로그로 확인).
  - 할 일: 다른 앱으로 전환하고 OS 날짜를 다음 날로 바꾼 뒤 게임으로 돌아온다.
  - 보여야 할 것: `OnDayChanged` 한 번, 팝업 한 번
  - 코드 준비: 화면 연결 필요 (`OnApplicationFocus`·`OnApplicationPause`가 모두 `RefreshDate`를 불러도 두 번째는 `false`라 이벤트는 한 번. 팝업은 `UI_AttendanceButton` 구독이 없음)
- [ ] Given 같은 날 안에서, When 다른 앱으로 전환했다가 돌아오면, Then 아무 일도 일어나지 않는다.
  - 할 일: 같은 날 안에서 다른 앱으로 전환했다가 돌아온다.
  - 보여야 할 것: 이벤트·팝업 변화 없음
  - 코드 준비: 됨 (매니저 코드만으로 확인됨)
- [ ] Given 어제 열어 둔 팝업에서 오늘 칸을 이미 받았을 때, When 날짜가 바뀌기 전 화면의 `ClaimButton`을 다시 누르려 해도, Then 보상이 두 번 더해지지 않는다.
  - 할 일: 오늘 받은 뒤 팝업을 열어 둔 채 `ClaimButton`을 다시 눌러 본다. 자정이 지난 뒤 눌렀을 때 새 날 보상 하나만 더해지는지도 본다.
  - 보여야 할 것: 보상이 두 번 더해지지 않는다.
  - 코드 준비: 됨 (UseCase가 누르는 순간 시계로 `CanExecute`를 다시 계산함. `ClaimButton` 연결 자체는 이슈 2 화면 연결 필요)
- [ ] Given 사이클 마지막 날 밤에 게임이 켜져 있을 때, When KST 자정이 지나면, Then 새 사이클이 시작되어 모든 칸의 `Check`가 꺼지고 1칸에 `Highlight`가 켜진다.
  - 할 일: 사이클 7일차(받은 상태)에서 KST 자정을 넘긴 뒤 팝업을 연다.
  - 보여야 할 것: 모든 칸 Check 꺼짐, 1칸 Highlight
  - 코드 준비: 화면 연결 필요 (데이터는 `RefreshDate`가 새 사이클로 바꾸지만 팝업·슬롯 갱신 코드는 stub, 자동 팝업은 `UI_AttendanceButton` 구독 없음)
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.
  - 할 일: Unity Editor에서 컴파일하고 Console을 연다.
  - 보여야 할 것: 컴파일 오류 없음
  - 코드 준비: 됨

#### 메모

- 이번 루프는 `UI_AttendanceButton`이 `OnDayChanged`를 구독해 팝업을 여는 부분(이슈 5 설명 5항)을 구현하지 않았다. 화면 연결 단계에서 이슈 3(자동 팝업·RedDot)과 함께 한다.
- 같은 날 앱 복귀에서는 타이머를 다시 걸지 않는다(문서 시그니처대로). 모바일에서 일시정지 중 대기 코루틴이 자정보다 늦게 깨질 수 있지만, 날짜가 바뀐 채 복귀하면 `RefreshDate`가 `true`를 돌려주고 타이머를 다시 걸어 보완된다.
- OS 시계를 과거로 되돌리면 `today != _currentDate`라 날짜 변경으로 처리되어 사이클 정리 없이 이벤트만 나간다. 문서에 없는 경우라 이번에는 다루지 않았다.
