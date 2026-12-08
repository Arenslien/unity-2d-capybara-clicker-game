# 이슈 4. 7일 기간제 사이클 진행과 초기화

- 기준 문서: `issues.md`(이슈 4), `prd.md`
- 상태: 시나리오 확정

## 정한 것

- 선행 결정: 이슈 4에 걸린 TODO ADR은 없다. ADR-3(7일 기간제 사이클)은 정해져 있고 시그니처를 바꾸는 결정이 아니다.
- PRD·이슈에서 그대로 가져온 이름: `Attendance.TryStartNewCycle(today)`, `AttendanceManager.Awake`, `AttendanceManager.Initialize`, `IAttendanceRepository.Save`. 이 이슈에서 새로 정한 이름은 없다.
- 이 이슈는 공개 시그니처를 바꾸지 않는다. `Attendance`(사이클 규칙)는 이미 `IsCycleOver`·`TryStartNewCycle`을 갖고 있고 `AttendanceTests`가 5개 완료 조건을 이미 확인한다. 고치는 것은 `AttendanceManager.Initialize`의 동작 하나다(`Awake`는 `Initialize`를 부르므로 따로 고치지 않는다).
- 완료 조건 5개는 모두 「기존 테스트로 충족」이다(아래 대조 표). 그러나 이슈 설명의 `Awake`/`Initialize` 동작(불러온 뒤 `TryStartNewCycle(오늘)`, 바뀌었으면 저장, 수령하지 않아도 접속하면 시작)은 지금 EditMode 테스트가 없다. `Attendance.TryStartNewCycle`만 확인할 뿐 `AttendanceManager.Initialize`가 부르는지, 저장하는지, 안 바뀌면 저장하지 않는지는 확인하지 않는다. 이 동작을 새 시나리오로 적는다.
- 이슈 2의 `Initialize`는 이벤트를 내지 않는다(이슈 2 시그니처). 새 사이클로 바뀌어도 `OnAttendanceChanged`는 내지 않는다(호출 시점에 구독자가 없는 `Awake`용이고, 날짜 변경 알림은 이슈 5).
- 이 동작을 넣으면 깨지는 기존 테스트 두 개가 있다. 둘 다 "시계가 8일인 채 `Initialize`한 끝난 사이클은 받을 수 없다"를 전제한 테스트인데, 이제 `Initialize`가 8일에 새 사이클을 시작하므로 전제가 틀린다. Red 단계에서 다음처럼 고친다(의도는 "끝난 사이클은 못 받는다"로 같고, 끝나는 순간을 `Initialize` 뒤 시계 이동으로 만든다).
  - `AttendanceManagerTests.사이클이_끝난_첫날에는_받을_수_없고_저장도_알림도_없다`
  - `ClaimAttendanceRewardUseCaseTests.사이클이_끝났으면_CanExecute와_Execute가_모두_false이고_재화를_더하지_않는다`
- 가짜 저장소 `FakeAttendanceRepository`(`AttendanceTestDoubles.cs`)는 `Load`가 같은 엔티티 인스턴스를 돌려주고 `Save`가 호출 순간의 값을 복사해 기록한다. 그대로 쓸 수 있어 테스트 더블은 바꾸지 않는다.

## 시그니처

#### `Assets/02.Scripts/Outgame/Attendance/3.Manager/AttendanceManager.cs` (고침)

`AttendanceManager : SingletonBehaviour<AttendanceManager>` — 공개 멤버는 그대로이고 `Initialize`의 동작만 더한다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 메서드 | `void Initialize(AttendanceRewards rewards, IAttendanceRepository repository, IClock clock)` | 이슈 2와 같다(`null` 인자는 `ArgumentNullException`). 오늘 KST 날짜로 `Load`한 뒤 `Attendance.TryStartNewCycle(오늘)`을 부르고, `true`(끝난 사이클이 새 사이클로 바뀜)일 때만 `repository.Save`를 한 번 부른다. 사이클이 이어지면 저장하지 않는다. 이벤트는 내지 않는다 |

바뀌는 기존 코드: `Initialize` 본문 한 곳(`_attendance = _repository.Load(Today);` 뒤에 새 사이클 판단과 저장). `Attendance`·`KstCalendar`·저장소·UseCase는 고치지 않는다.

#### 테스트 파일

| 파일 | 클래스 | 대상 | 새로 만듦 / 더함 |
| --- | --- | --- | --- |
| `Assets/02.Scripts/Tests/Editor/AttendanceManagerTests.cs` | `AttendanceManagerTests` | `AttendanceManager.Initialize` | 더함(기존 `사이클이_끝난_첫날에는_받을_수_없고_저장도_알림도_없다`는 고침) |
| `Assets/02.Scripts/Tests/Editor/ClaimAttendanceRewardUseCaseTests.cs` | `ClaimAttendanceRewardUseCaseTests` | `ClaimAttendanceRewardUseCase.CanExecute`·`Execute` | 더함(없음, 기존 `사이클이_끝났으면_...`만 고침) |

## 테스트 시나리오

날짜 표기는 `AttendanceManagerTests`와 같다. `N일`은 2026-12-N이고, 시계가 `N일`이면 `FakeClock`이 그날 UTC 00:00(KST 09:00)이다.

### 정상

- [x] [정상] AttendanceManager.Initialize — 저장소가 시작 1일·3칸(1·3·6일에 받음)·마지막 6일을 돌려주고 시계가 10일이면 `Get()`은 시작 10일·0칸·마지막 수령일 `null`이고 `CanClaimToday`는 `true`다
- [x] [정상] AttendanceManager.Initialize — 위 상태(시계 10일)에서 `Save`가 정확히 한 번 불리고 저장한 값은 시작 10일·0칸·마지막 수령일 `null`이다
- [x] [정상] AttendanceManager.TryClaim — 끝난 사이클을 10일에 `Initialize`(접속만, 받지 않음)한 뒤 시계를 12일로 옮겨 받으면 `true`이고 시작 10일·1칸·마지막 12일이며 `Save`는 모두 두 번이다. 시계를 16일로 옮기면 `CanClaimToday`는 `true`(같은 사이클), 17일이면 `false`다
- [x] [정상] AttendanceManager.Initialize — 저장소가 시작 10일·0칸·`null`(접속만 하고 받지 않은 채 저장된 값)을 돌려주고 시계가 10일(같은 날 다시 들어옴)이면 시작일은 10일 그대로이고 `Save`는 불리지 않는다 (이미 동작)

### 경계

- [x] [경계] AttendanceManager.Initialize — 저장소가 시작 1일·3칸·마지막 6일을 돌려주고 시계가 7일(사이클 마지막 날)이면 `Get()`은 시작 1일·3칸·마지막 6일 그대로이고 `Save`는 불리지 않는다 (이미 동작)
- [x] [경계] AttendanceManager.Initialize — 같은 상태에서 시계가 8일(사이클이 끝난 첫날)이면 `Get()`은 시작 8일·0칸·`null`이고 `Save`는 한 번 불린다
- [x] [경계] AttendanceManager.Initialize — 사이클 1일에 1~7일 매일 받아 7칸·마지막 7일이고 시계가 8일이면 `Get()`은 시작 8일·0칸이고 `CanClaimToday`는 `true`이며 `Save`는 한 번 불린다
- [x] [경계] AttendanceManager.Initialize — 시작 1일 사이클에서 시계가 UTC 12-07 14:59(KST 7일 23:59)이면 사이클을 유지하고 `Save`는 불리지 않는다. 시계가 UTC 12-07 15:00(KST 8일 00:00)이면 시작 8일·0칸의 새 사이클이 되고 `Save`는 한 번 불린다
- [x] [경계] AttendanceManager.CanClaimToday·TryClaim — 시작 1일·6칸·마지막 6일을 시계 7일에 `Initialize`한 뒤 시계를 8일로 옮기면 `CanClaimToday`와 `TryClaim`은 모두 `false`이고 저장·알림은 없으며 6칸 그대로다. 기존 `사이클이_끝난_첫날에는_받을_수_없고_저장도_알림도_없다`를 이렇게 고친다 (이미 동작)

### 예외

- [x] [예외] AttendanceManager.Initialize — 끝난 사이클이 새 사이클로 바뀌어도 `OnAttendanceChanged`는 나가지 않는다(`Initialize` 전에 구독해 두고 시계 8일·시작 1일·6칸 상태로 부르면 호출 횟수는 0이다) (이미 동작)
- [x] [예외] ClaimAttendanceRewardUseCase.CanExecute·Execute — 시작 1일·6칸·마지막 6일을 시계 7일에 `Initialize`한 뒤 시계를 8일로 옮기면 `CanExecute`와 `Execute`는 모두 `false`이고 재화는 더해지지 않는다. 기존 `사이클이_끝났으면_CanExecute와_Execute가_모두_false이고_재화를_더하지_않는다`를 이렇게 고친다 (이미 동작)

### 완료 조건 대조

| EditMode 완료 조건 | 맡는 시나리오 |
| --- | --- |
| Given 1일에 시작한 사이클에서, When 1·3·6일에 받으면, Then 3칸을 받았다 | (기존 테스트로 충족) `AttendanceTests.빠진_날이_있어도_사이클_안이면_다음_칸을_받는다` |
| Given 1일에 시작한 사이클에서, Then 7일까지는 같은 사이클이고 8일에는 끝난 사이클이다 | (기존 테스트로 충족) `AttendanceTests.시작일부터_7일째까지는_같은_사이클이다` |
| Given 1·3·6일에 받은 사이클에서, When 10일에 접속하면, Then 10일 시작 사이클이 되고 1일차를 받을 수 있다 | (기존 테스트로 충족) `AttendanceTests.일_삼_육_십일에_접속하면_십일에_새_사이클_첫_칸을_받는다` |
| Given 끝난 사이클에서, When 10일에 접속만 하고 12일에 받으면, Then 사이클 시작일은 10일이고 16일까지 이어진다 | (기존 테스트로 충족) `AttendanceTests.접속만_하고_받지_않아도_접속일에_새_사이클이_시작된다` |
| Given 1일부터 7일까지 매일 받았을 때, When 8일에 접속하면, Then 받은 칸 0인 새 사이클이 된다 | (기존 테스트로 충족) `AttendanceTests.칠일_연속_받으면_칠칸을_모두_받고_팔일째에_초기화된다` |
| (이슈 설명 4항) `Awake`/`Initialize`가 끝난 사이클을 오늘 시작하는 새 사이클로 바꾸고 바뀌었으면 저장한다 | [정상] `Initialize` 새 사이클 값 / [정상] `Initialize` 저장 한 번 / [경계] 8일 끝난 첫날 / [경계] 7칸 모두 받고 8일 / [경계] KST 자정 직전·직후 |
| (이슈 설명 4항) 사이클이 이어지면 저장하지 않는다 | [정상] 시작 10일 0칸 같은 날 재진입 / [경계] 마지막 날(7일) 유지 / [경계] KST 7일 23:59 유지 |
| (이슈 설명 4항) 수령하지 않아도 접속하면 시작하고, 접속만 하고 재시작해도 시작일이 그대로다 | [정상] 10일 접속 뒤 12일 수령으로 시작 10일 유지 / [정상] 시작 10일 0칸 같은 날 재진입 |
| 시그니처에서 나옴(`Initialize`는 이벤트를 내지 않는다, 끝난 사이클은 받을 수 없다는 기존 테스트 둘의 전제 변경) | [예외] `OnAttendanceChanged` 없음 / [경계] 시계 이동 뒤 `CanClaimToday`·`TryClaim` `false` / [예외] UseCase 시계 이동 뒤 `false` |

## Play로 확인

OS 날짜를 바꿔 확인한다. 매니저가 `SystemClock`을 직접 만들어 가짜 시계를 넣을 수 없다.

- [ ] Given 오늘 1일차를 받은 계정에서, When OS 날짜를 다음 날로 바꾸고 Play로 들어오면, Then 팝업이 자동으로 뜨고 2칸에 `Highlight`가 켜지며, 받으면 2일차 보상(젬 20)이 더해진다.
- [ ] Given 1일차만 받은 계정에서, When OS 날짜를 사이클 시작일로부터 7일 뒤(8일째)로 바꾸고 Play로 들어오면, Then 모든 칸의 `Check`가 꺼지고 1칸에 `Highlight`가 켜진다.
- [ ] Given 사이클이 끝난 계정으로 접속만 하고 받지 않았을 때, When Play를 멈추고 같은 날 다시 들어오면, Then 사이클 시작일은 처음 접속한 날 그대로다(PlayerPrefs 값으로 확인).
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

## 자율 루프 결과

### 이슈 4. 7일 기간제 사이클 진행과 초기화 — 완료(EditMode 범위)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 시나리오 11개(새 테스트 9 + 기존 테스트 고침 2), 이미 동작 5개, 기존 `AttendanceTests`가 맡은 완료 조건 5개 |
| Red | OK | 실패 6개(구현 없음 0, 동작 없음 6), 이미 동작 5개 통과 |
| Green | OK | 1번째 시도에 통과, 이슈 4 실패 6 → 0 |
| 검증 | OK | EditMode 조건 6/6 충족(기존 5 + `Initialize` 동작), 가짜 구현 없음 |
| Refactor | OK | 고칠 것 없음, 테스트 105개 유지 |
| 커밋 | OK | 이 커밋 |

#### Play로 확인 (사람이 볼 것)

- [ ] Given 오늘 1일차를 받은 계정에서, When OS 날짜를 다음 날로 바꾸고 Play로 들어오면, Then 팝업이 자동으로 뜨고 2칸에 `Highlight`가 켜지며, 받으면 2일차 보상(젬 20)이 더해진다.
  - 할 일: 1일차를 받은 뒤 Play를 멈추고 OS 날짜를 다음 날로 바꿔 다시 Play한다.
  - 보여야 할 것: 팝업이 자동으로 뜨고 2칸에 Highlight, 받으면 젬 +20
  - 코드 준비: 화면 연결 필요 (자동 팝업·RedDot은 이슈 3 구현이 없고, `UI_AttendancePopup.Refresh`·`OnClaimClicked`, `UI_AttendanceSlot.SetState`는 stub)
- [ ] Given 1일차만 받은 계정에서, When OS 날짜를 사이클 시작일로부터 7일 뒤(8일째)로 바꾸고 Play로 들어오면, Then 모든 칸의 `Check`가 꺼지고 1칸에 `Highlight`가 켜진다.
  - 할 일: 1일차만 받은 뒤 OS 날짜를 시작일 +7일로 바꿔 다시 Play하고 팝업을 연다.
  - 보여야 할 것: 모든 칸 Check 꺼짐, 1칸 Highlight
  - 코드 준비: 화면 연결 필요 (데이터는 `AttendanceManager.Initialize`가 새 사이클로 바꾸지만 `Check`·`Highlight`를 그리는 팝업·슬롯 코드가 stub)
- [ ] Given 사이클이 끝난 계정으로 접속만 하고 받지 않았을 때, When Play를 멈추고 같은 날 다시 들어오면, Then 사이클 시작일은 처음 접속한 날 그대로다(PlayerPrefs 값으로 확인).
  - 할 일: 끝난 사이클 계정으로 Play만 했다가 멈추고 같은 날 다시 Play한 뒤 `{이메일}_Attendance_CycleStartDate` PlayerPrefs 값을 본다.
  - 보여야 할 것: 첫 접속일 값 그대로
  - 코드 준비: 됨 (UI 없이 볼 수 있음. 다만 SampleScene에서 로그인 상태와 `AttendanceManager` 연결은 Play에서 확인해야 함)
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.
  - 할 일: Unity Editor에서 컴파일하고 Console을 연다.
  - 보여야 할 것: 컴파일 오류 없음
  - 코드 준비: 됨

#### 메모

- 시계 이동 뒤 `CanClaimToday`·`TryClaim`을 확인하도록 기존 테스트 둘(`AttendanceManagerTests.사이클이_끝난_첫날에는_받을_수_없고_저장도_알림도_없다`, `ClaimAttendanceRewardUseCaseTests.사이클이_끝났으면_CanExecute와_Execute가_모두_false이고_재화를_더하지_않는다`)을 Red에서 고쳤다. `Initialize`가 8일에 새 사이클을 시작하게 되어 "8일로 `Initialize`한 끝난 사이클은 못 받는다"는 전제가 틀려졌기 때문이다.
- 이슈 4의 Play 확인 문구(「OS 날짜를 바꿔 확인한다. 매니저가 `SystemClock`을 직접 만들어 가짜 시계를 넣을 수 없다」)는 이슈 2에서 `Initialize` 주입이 생긴 뒤로 맞지 않는다. `issues.md`·`prd.md`는 이 루프에서 고치지 않았다.
