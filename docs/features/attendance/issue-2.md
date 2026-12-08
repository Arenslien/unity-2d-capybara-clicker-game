# 이슈 2. 오늘 출석 보상 수령과 저장

- 기준 문서: `issues.md`(이슈 2), `prd.md`
- 상태: 시나리오 확정

## 정한 것

- 선행 결정: 이슈 2에 걸린 TODO ADR은 없다. ADR-6(구조), ADR-10(저장 구조), ADR-11(팝업 Canvas)은 이미 정해져 있고, 이슈 1에서 ADR-9 TODO(골드·젬만 허용)도 정했다.
- PRD·이슈에서 그대로 가져온 이름: `IReadOnlyAttendance`, `Get()`, `CanClaimToday`, `TryClaim()`, `OnAttendanceChanged`, `ClaimAttendanceRewardUseCase`, `CanExecute`, 팝업 자식 이름(`ClaimButton`, `Label`, `MessageText`, `Check`, `Highlight`, `Confetti`).
- 이 이슈에서 새로 정한 이름: `ClaimAttendanceRewardUseCase.Execute()`, 칸의 `SetState(bool isClaimed, bool isReady)`, 팝업의 `_confettiSeconds`, 테스트 클래스 `PlayerPrefsAttendanceRepositoryTests`.
- `IReadOnlyAttendance`는 `Attendance`가 이미 내놓는 읽기 멤버(`CycleStartDate`, `ClaimedCount`, `LastClaimDate`, `IsCycleOver`, `HasClaimedOn`, `CanClaim`)만 담는다. 바꾸는 메서드(`TryClaim`, `TryStartNewCycle`)는 넣지 않는다(`IReadOnlyUpgrade`와 같은 역할). 그래서 `Attendance`의 본문은 고치지 않고 `: IReadOnlyAttendance`만 더한다.
- `AttendanceManager.Awake` 순서: 테이블 검사(이슈 1) → 로그인 확인 → 저장소·시계 만들기 → `Load`. 로그인하지 않았으면 `UpgradeManager`·`CurrencyManager`와 같이 경고를 남기고 `LoginScene`을 연 뒤 돌아온다(오늘 시작하는 빈 사이클만 채워 둔다).
- `Awake`는 `TryStartNewCycle`을 부르지 않는다(이슈 4). 그래서 이 이슈에서는 저장된 사이클이 이미 끝났으면 `CanClaimToday`가 `false`이고 팝업은 "수령 완료" 쪽으로 보인다. 이슈 4에서 `Awake`가 새 사이클을 시작하면 풀린다.
- 팝업 표시 규칙: `CanClaimToday`이면 `ClaimButton` 켬·"보상 수령"·"오늘 출석 보상을 받으세요."이고, 아니면 `interactable = false`·"수령 완료"·"내일 다시 와 주세요."이다. 받은 칸(`index < ClaimedCount`)은 `Check`, 받을 수 있을 때의 `index == ClaimedCount` 칸은 `Highlight`를 켠다.
- 재화가 늘어난 HUD 표시는 기존 `UI_Currency`가 `OnCurrencyChanged`로 갱신하므로 이 이슈에서 UI를 더하지 않는다.
- 수령 칸(일차)은 `TryClaim` 성공 뒤의 `Get().ClaimedCount`로 구한다(방금 받은 칸이 곧 받은 칸 수).
- 사람이 「AttendanceManager와 ClaimAttendanceRewardUseCase를 EditMode로 확인할 시나리오를 더해서 Red부터 다시」로 정했다(2026-12-08). 이전에는 둘을 Play로만 확인하기로 했으나(ADR-2·ADR-6의 단점) 이 지시로 EditMode 대상이 된다. 테스트할 수 있게 가장 작은 변경 두 가지를 고른다.
  - 매니저: `public void Initialize(AttendanceRewards rewards, IAttendanceRepository repository, IClock clock)`를 더한다. `Awake`는 테이블 검사와 로그인 확인 뒤 저장소·시계를 `new`로 만들어 이 메서드를 부른다(outgame 규칙의 "Manager는 저장소 구현을 직접 `new`" 예외는 그대로다). EditMode 테스트는 씬 없이 `new GameObject().AddComponent<AttendanceManager>()`로 만들고(EditMode에서는 `[ExecuteAlways]`가 없는 MonoBehaviour의 `Awake`가 불리지 않는다) 가짜 저장소·가짜 시계로 `Initialize`를 직접 부른다. Red에서 `Awake`가 불리지 않는지 먼저 확인한다.
  - 유스케이스: `ClaimAttendanceRewardUseCase(AttendanceManager attendance, Action<Currency> addCurrency)` 생성자를 더하고, 기본 생성자는 `this(AttendanceManager.Instance, amount => CurrencyManager.Instance.Add(amount))`로 넘긴다. `PurchaseUpgradeUseCase`처럼 화면 코드는 기본 생성자만 쓴다. `CurrencyManager`(범위 밖 파일)는 고치지 않는다. `CurrencyManager.Add`는 `Awake`로 만든 저장소가 있어야 해서 EditMode에서 부를 수 없기 때문에 재화 더하기만 델리게이트로 받는다.
  - 이 변경은 `prd.md` ADR-2·ADR-6의 「매니저는 가짜 시계로 테스트할 수 없다, Play로 확인한다」 단점 문장과 어긋난다. `prd.md`는 이 단계에서 고치지 않으므로 사람이 나중에 갱신한다.
- `CanExecute`가 `true`인데 `TryClaim`이 `false`인 경우(UseCase의 둘째 실패 경로)는 실제 매니저에서는 같은 상태를 두 번 읽으므로 만들 수 없다. 그래서 시나리오로 만들지 않고 `CanExecute`가 `false`인 경우로 「실패하면 재화가 늘지 않는다」를 확인한다.
- 기본 생성자(`AttendanceManager.Instance`·`CurrencyManager.Instance`)와 `Awake`의 로그인 확인·`LoginScene` 열기는 EditMode에서 확인하지 않고 Play로 확인한다.

## 시그니처

#### `Assets/02.Scripts/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs` (새로 만듦)

`public interface IReadOnlyAttendance` — 출석 상태를 읽기만 하는 약속. 상태는 `AttendanceManager.TryClaim`으로만 바꾼다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 프로퍼티 | `DateTime CycleStartDate { get; }` | — |
| 프로퍼티 | `int ClaimedCount { get; }` | — |
| 프로퍼티 | `DateTime? LastClaimDate { get; }` | 아직 받지 않았으면 `null` |
| 메서드 | `bool IsCycleOver(DateTime today)` | — |
| 메서드 | `bool HasClaimedOn(DateTime today)` | — |
| 메서드 | `bool CanClaim(DateTime today)` | — |

#### `Assets/02.Scripts/Outgame/Attendance/4.Domain/Attendance.cs` (고침)

`public class Attendance : IReadOnlyAttendance` — 구현 관계만 더한다. 멤버와 동작은 그대로다.

#### `Assets/02.Scripts/Outgame/Attendance/3.Manager/AttendanceManager.cs` (고침)

`AttendanceManager : SingletonBehaviour<AttendanceManager>` — 이슈 1의 보상 테이블 검사와 `GetReward` 위에 출석 상태를 붙인다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 필드 | `private Attendance _attendance` / `private IAttendanceRepository _repository` / `private IClock _clock` | — |
| 이벤트 | `event Action<IReadOnlyAttendance> OnAttendanceChanged` | — |
| Unity 메서드 | `protected override void Awake()` | 이슈 1의 예외는 그대로. 로그인한 이메일이 없으면 경고를 남기고 `LoginScene`을 연다(오늘 시작하는 빈 사이클만 채운다). 있으면 `PlayerPrefsAttendanceRepository(이메일)`·`SystemClock`을 `new`로 만들어 `Initialize`를 부른다 |
| 메서드 | `void Initialize(AttendanceRewards rewards, IAttendanceRepository repository, IClock clock)` | `rewards`·`repository`·`clock`이 `null`이면 각각 `ArgumentNullException`. 받은 값을 필드에 담고 오늘 KST 날짜(`KstCalendar.ToDate(clock.UtcNow)`)로 `repository.Load`해 출석 상태를 만든다. 이벤트는 내지 않는다 |
| 메서드 | `IReadOnlyAttendance Get()` | — |
| 프로퍼티 | `bool CanClaimToday { get; }` | 지금 시계의 KST 날짜로 `Attendance.CanClaim`을 돌려준다 |
| 메서드 | `bool TryClaim()` | `Attendance.TryClaim(오늘)`이 `false`면 `false`를 돌려주고 저장도 알림도 하지 않는다. 성공하면 저장한 뒤 `OnAttendanceChanged`를 한 번 내고 `true` |

#### `Assets/02.Scripts/Outgame/Attendance/2.UseCase/ClaimAttendanceRewardUseCase.cs` (새로 만듦)

`public class ClaimAttendanceRewardUseCase` — 상태를 들지 않는다. 오늘 출석 수령 한 번을 `CanExecute` → `AttendanceManager.TryClaim` → `CurrencyManager.Add(보상)` 순서로 묶는다(`PurchaseUpgradeUseCase`와 같은 모양).

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 생성자 | `ClaimAttendanceRewardUseCase(AttendanceManager attendance, Action<Currency> addCurrency)` | `attendance`나 `addCurrency`가 `null`이면 `ArgumentNullException` |
| 생성자 | `ClaimAttendanceRewardUseCase()` | `this(AttendanceManager.Instance, amount => CurrencyManager.Instance.Add(amount))`. 화면 코드가 쓴다. Play 전용 |
| 메서드 | `bool CanExecute()` | `attendance.CanClaimToday`를 돌려준다. 상태를 바꾸지 않는다 |
| 메서드 | `bool Execute()` | `CanExecute()`가 `false`면 `false`(재화·저장 모두 그대로). `attendance.TryClaim()`이 `false`면 재화를 더하지 않고 `false`. 성공하면 방금 받은 칸의 보상(`attendance.GetReward(attendance.Get().ClaimedCount)`)을 `addCurrency`로 한 번 더하고 `true` |

#### `Assets/02.Scripts/UI/Attendance/UI_AttendanceSlot.cs` (고침)

`public class UI_AttendanceSlot : MonoBehaviour` — 이슈 1의 `SetReward`에 칸 상태 표시를 더한다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 필드 | `[SerializeField] private GameObject _check` / `[SerializeField] private GameObject _highlight` | — |
| 메서드 | `void SetState(bool isClaimed, bool isReady)` | 검사하지 않는다. `Check`를 `isClaimed`로, `Highlight`를 `isReady`로 켜고 끈다 |

#### `Assets/02.Scripts/UI/Attendance/UI_AttendancePopup.cs` (고침)

`public class UI_AttendancePopup : MonoBehaviour` — 이슈 1의 열기·닫기·보상 표시에 수령 버튼과 상태 갱신을 더한다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 필드 | `[SerializeField] private Button _claimButton` / `[SerializeField] private TextMeshProUGUI _claimLabel` / `[SerializeField] private TextMeshProUGUI _messageText` / `[SerializeField] private GameObject _confetti` / `[SerializeField] private float _confettiSeconds` | — |
| Unity 메서드 | `private void Start()` | 이슈 1의 동작에 더해 `OnAttendanceChanged`를 구독하고 `ClaimButton` 리스너를 연결한 뒤 한 번 갱신한다 |
| Unity 메서드 | `private void OnDestroy()` | 이벤트 구독과 버튼 리스너를 해제한다. `AttendanceManager`가 이미 없어도 예외를 던지지 않는다 |
| 메서드 | `private void Refresh(IReadOnlyAttendance attendance)` | 칸마다 `SetState`, `ClaimButton`의 `interactable`·`Label`, `MessageText`를 위 「정한 것」의 표시 규칙대로 갱신한다 |
| 메서드 | `private void OnClaimClicked()` | `ClaimAttendanceRewardUseCase.Execute()`가 `false`면 아무것도 하지 않는다. `true`면 `Confetti`를 `_confettiSeconds` 동안 보여 준다 |

#### 테스트 파일

| 파일 | 클래스 | 대상 | 새로 만듦 / 더함 |
| --- | --- | --- | --- |
| `Assets/02.Scripts/Tests/Editor/PlayerPrefsAttendanceRepositoryTests.cs` | `PlayerPrefsAttendanceRepositoryTests` | `PlayerPrefsAttendanceRepository`(저장·불러오기, 깨진 값) | 새로 만듦 |
| `Assets/02.Scripts/Tests/Editor/AttendanceTests.cs` | `AttendanceTests` | `Attendance`의 `IReadOnlyAttendance` 구현 | 더함 |
| `Assets/02.Scripts/Tests/Editor/AttendanceManagerTests.cs` | `AttendanceManagerTests` | `AttendanceManager`(`Initialize`, `Get`, `CanClaimToday`, `TryClaim`, `GetReward`, `OnAttendanceChanged`) | 새로 만듦 |
| `Assets/02.Scripts/Tests/Editor/ClaimAttendanceRewardUseCaseTests.cs` | `ClaimAttendanceRewardUseCaseTests` | `ClaimAttendanceRewardUseCase` | 새로 만듦 |
| `Assets/02.Scripts/Tests/Editor/AttendanceTestDoubles.cs` | `FakeClock`, `FakeAttendanceRepository` | 두 테스트 파일이 함께 쓰는 가짜 시계와 가짜 저장소(시나리오 없음) | 새로 만듦 |

- 저장소는 `Attendance` 엔티티·`KstCalendar`와 대상이 달라 새 파일로 만든다. `IReadOnlyAttendance` 구현 확인은 `Attendance`가 대상이라 기존 `AttendanceTests`에 더한다.
- 매니저와 유스케이스는 각각 대상이 달라 새 파일로 만든다. 가짜는 두 파일이 같이 써서 따로 둔다.
  - `FakeClock`: `IClock`을 구현하고 `UtcNow`를 테스트가 정한다(`Day(n)`의 시각은 UTC `Day(n)` 00:00, 곧 KST `Day(n)` 09:00).
  - `FakeAttendanceRepository`: `IAttendanceRepository`를 구현한다. `Load(today)`는 테스트가 정한 `Attendance`를 돌려주고 넘겨받은 `today`를 기록한다. `Save`는 호출 횟수와 호출 순간의 세 값(사이클 시작일·받은 칸 수·마지막 수령일)을 기록한다(매니저가 들고 있는 엔티티는 나중에 바뀌므로 복사해 둔다).
  - 매니저 테스트는 `[SetUp]`에서 `new GameObject().AddComponent<AttendanceManager>()`로 만들고 `Initialize`를 부르며, `[TearDown]`에서 `Object.DestroyImmediate`로 지운다. 보상은 `AttendanceRewardsTests`와 같은 기획 테이블(젬 10 / 젬 20 / 골드 10,000 / 젬 30 / 젬 40 / 골드 20,000 / 젬 50)을 쓴다.
  - 유스케이스 테스트는 같은 매니저를 만들고, `addCurrency`는 받은 `Currency`를 목록에 쌓는 델리게이트다(쌓는 순간의 `Get().ClaimedCount`도 같이 적는다).
- `UI_AttendancePopup`, `UI_AttendanceSlot`은 화면이 필요해 EditMode 테스트 대상이 아니다. Play로 확인한다.
- 저장소 테스트는 테스트 전용 이메일을 쓰고, 끝날 때 그 이메일의 PlayerPrefs 키 세 개(`spec-fixed.md` 3장)를 지운다.

## 테스트 시나리오

날짜는 `Day(n)` = 2026-12-01에서 n-1일 뒤로 쓴다. 이슈 2에는 EditMode 완료 조건이 5개 있고, 저장소(`0751aaa`)와 엔티티는 이미 커밋되어 있어 저장소·`IReadOnlyAttendance` 시나리오는 Red에서 처음부터 통과한다(`(이미 동작)`). 매니저·유스케이스 시나리오(33개)는 `Initialize`·`CanClaimToday`·`TryClaim`·`Execute`가 아직 구현되지 않아 Red에서 실패해야 하므로 `(이미 동작)`을 붙이지 않는다.

매니저·유스케이스 시나리오의 시계는 별말이 없으면 `Day(n)`의 UTC 00:00(KST `Day(n)` 09:00)이다. 「사이클 `Day(a)`·`k`칸·마지막 `Day(b)`」는 가짜 저장소가 `Load`에서 `Attendance(Day(a), k, Day(b))`를 돌려준다는 뜻이다. 「새 사이클」은 `Attendance.StartCycle(오늘)`과 같은 0칸 상태다.

### 정상

- [x] [정상] `Attendance.TryClaim` — 1일에 시작한 사이클에서 1일에 받으면 `true`를 돌려주고 `ClaimedCount`는 1, `LastClaimDate`는 1일이다 (기존 테스트: `AttendanceTests.빠진_날이_있어도_사이클_안이면_다음_칸을_받는다`, `AttendanceTests.하루에_한_번만_받을_수_있다`)
- [x] [정상] `Attendance.TryClaim` — 1일에 한 번 받은 뒤 같은 1일에 다시 받으면 `false`를 돌려주고 `ClaimedCount`는 1 그대로다 (기존 테스트: `AttendanceTests.하루에_한_번만_받을_수_있다`)
- [x] [정상] `PlayerPrefsAttendanceRepository` `Save`→`Load` — 이메일 A로 사이클 시작일 1일·받은 칸 3·마지막 수령일 6일을 저장하고 같은 이메일 A로 `Load(Day(6))`하면 세 값이 모두 같다 (이미 동작)
- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 이메일 B로 저장한 상태만 있을 때 이메일 A로 `Load(Day(3))`하면 `CycleStartDate`는 3일, `ClaimedCount`는 0, `LastClaimDate`는 `null`이다 (이미 동작)
- [x] [정상] `PlayerPrefsAttendanceRepository` `Save`/`Load` — 이메일 A는 3칸, 이메일 B는 1칸을 저장한 뒤 각자의 이메일로 `Load`하면 A는 3칸, B는 1칸이고 서로 덮어쓰지 않는다 (이미 동작)
- [x] [정상] `Attendance`의 `IReadOnlyAttendance` 구현 — 1일에 시작해 1일에 받은 `Attendance`를 `IReadOnlyAttendance`로 읽으면 `CycleStartDate`는 1일, `ClaimedCount`는 1, `LastClaimDate`는 1일이고 `CanClaim(Day(1))`은 `false`, `HasClaimedOn(Day(1))`은 `true`, `IsCycleOver(Day(8))`은 `true`다 (이미 동작)
- [x] [정상] `AttendanceManager.Initialize` — 시계가 UTC 2026-12-04 15:00(KST 12-05 00:00)이면 저장소 `Load`에 `Day(5)`를 넘긴다
- [x] [정상] `AttendanceManager.Initialize`·`Get` — 저장소가 사이클 `Day(1)`·3칸·마지막 `Day(6)`을 돌려주고 시계가 `Day(7)`이면 `Get()`의 `CycleStartDate`는 1일, `ClaimedCount`는 3, `LastClaimDate`는 6일이다
- [x] [정상] `AttendanceManager.CanClaimToday` — 새 사이클(`Day(3)` 시작, 0칸)이고 시계가 `Day(3)`이면 `true`다
- [x] [정상] `AttendanceManager.TryClaim` — 새 사이클(`Day(1)` 시작)에서 시계가 `Day(1)`일 때 `true`를 돌려주고 `Get().ClaimedCount`는 1, `Get().LastClaimDate`는 1일이며 `CanClaimToday`는 `false`다
- [x] [정상] `AttendanceManager.TryClaim` — 성공하면 저장소 `Save`가 정확히 한 번 불리고, 저장한 값은 사이클 시작일 1일·받은 칸 1·마지막 수령일 1일이다
- [x] [정상] `AttendanceManager.OnAttendanceChanged` — `TryClaim`이 성공하면 이벤트가 정확히 한 번 나가고, 넘어온 `IReadOnlyAttendance`의 `ClaimedCount`는 1, `LastClaimDate`는 1일이다
- [x] [정상] `AttendanceManager.TryClaim` — 이벤트 핸들러가 불리는 시점에 저장소 `Save`는 이미 한 번 불렸다(저장한 뒤 알린다)
- [x] [정상] `AttendanceManager.TryClaim` — `Day(1)`에 받은 뒤 시계를 `Day(2)`로 옮기면 `CanClaimToday`는 `true`이고 `TryClaim()`은 `true`, `ClaimedCount`는 2, `LastClaimDate`는 2일이며 `Save`는 모두 두 번 불렸다
- [x] [정상] `AttendanceManager.GetReward` — 기획 테이블로 `Initialize`하면 `GetReward(2)`는 `Currency(Gem, 20)`, `GetReward(3)`은 `Currency(Gold, 10000)`이다
- [x] [정상] `ClaimAttendanceRewardUseCase.CanExecute` — 새 사이클(`Day(1)` 시작)에서 시계가 `Day(1)`이면 `true`를 돌려주고, 부르기만 해서는 `addCurrency`가 불리지 않고 `ClaimedCount`는 0 그대로다
- [x] [정상] `ClaimAttendanceRewardUseCase.Execute` — 새 사이클에서 시계가 `Day(1)`이면 `true`를 돌려주고 `addCurrency`가 `Currency(Gem, 10)`으로 정확히 한 번 불리며 `Get().ClaimedCount`는 1이다
- [x] [정상] `ClaimAttendanceRewardUseCase.Execute` — 사이클 `Day(1)`·2칸·마지막 `Day(2)`에서 시계가 `Day(3)`이면 `true`를 돌려주고 `addCurrency`는 `Currency(Gold, 10000)`으로 한 번 불린다(받은 칸 3의 보상)
- [x] [정상] `ClaimAttendanceRewardUseCase.Execute` — `addCurrency`가 불리는 시점에 `Get().ClaimedCount`는 이미 1이다(`TryClaim`을 한 뒤에 재화를 더한다)
- [x] [정상] `ClaimAttendanceRewardUseCase.CanExecute` — `Execute`가 성공한 직후 `CanExecute()`는 `false`다

### 경계

- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 아무것도 저장하지 않은 이메일로 `Load(Day(3))`하면 예외 없이 3일 시작·0칸·`LastClaimDate` `null`인 새 사이클이 나온다 (이미 동작)
- [x] [경계] `PlayerPrefsAttendanceRepository` `Save`→`Load` — 받은 칸 0, 마지막 수령일 `null`인 사이클(1일 시작)을 저장하고 `Load(Day(1))`하면 0칸이고 `LastClaimDate`는 `null`이다(빈 문자열로 저장한 값이 `null`로 돌아온다) (이미 동작)
- [x] [경계] `PlayerPrefsAttendanceRepository` `Save`→`Load` — 1일 시작, 받은 칸 7(최대), 마지막 수령일 7일인 사이클을 저장하고 `Load(Day(7))`하면 7칸·마지막 수령일 7일이 그대로 나온다 (이미 동작)
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 사이클이 이미 끝난 상태(1일 시작, 1칸, 마지막 수령일 1일)를 저장하고 `Load(Day(10))`하면 `CycleStartDate`는 1일 그대로다(새 사이클로 바꾸는 일은 불러오기가 아니라 이슈 4의 `TryStartNewCycle`이 한다) (이미 동작)
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 받은 칸 수가 8(최대 7 초과)로 저장되어 있으면 예외 없이 `Load(Day(5))`의 새 사이클(5일 시작, 0칸)이 나온다 (이미 동작)
- [x] [경계] `AttendanceManager.CanClaimToday` — `Day(5)` 새 사이클에서 UTC 2026-12-05 14:59:59.999(KST 12-05 23:59:59.999)에 `TryClaim`이 성공한 뒤, 같은 시각에 `CanClaimToday`는 `false`이고 `TryClaim()`은 `false`다
- [x] [경계] `AttendanceManager.CanClaimToday` — 위 상태에서 시계를 UTC 2026-12-05 15:00:00(KST 12-06 00:00)으로 옮기면 `CanClaimToday`는 `true`이고 `TryClaim()`은 `true`, `LastClaimDate`는 6일이다
- [x] [경계] `AttendanceManager.TryClaim` — 사이클 `Day(1)`·6칸·마지막 `Day(6)`에서 시계가 `Day(7)`(사이클 마지막 날)이면 `CanClaimToday`는 `true`이고 `TryClaim()`은 `true`, `ClaimedCount`는 7이다
- [x] [경계] `AttendanceManager.CanClaimToday` — 사이클 `Day(1)`·6칸·마지막 `Day(6)`에서 시계가 `Day(8)`(사이클이 끝난 첫날)이면 `CanClaimToday`는 `false`, `TryClaim()`은 `false`이고, `Save`와 `OnAttendanceChanged`는 불리지 않으며 `ClaimedCount`는 6 그대로다(새 사이클 시작은 이슈 4)
- [x] [경계] `AttendanceManager.CanClaimToday` — 사이클 `Day(1)`·7칸·마지막 `Day(7)`에서 시계가 `Day(7)`이면 `false`다(칸을 모두 받음)
- [x] [경계] `ClaimAttendanceRewardUseCase.Execute` — 사이클 `Day(1)`·6칸·마지막 `Day(6)`에서 시계가 `Day(7)`이면 `true`를 돌려주고 `addCurrency`는 `Currency(Gem, 50)`으로 한 번 불리며 `ClaimedCount`는 7이고 뒤이은 `CanExecute()`는 `false`다
- [x] [경계] `ClaimAttendanceRewardUseCase.Execute` — 새 사이클(`Day(1)` 시작)에서 `Day(1)`에 `Execute`한 뒤 시계를 `Day(2)`로 옮겨 다시 `Execute`하면 둘 다 `true`이고 `addCurrency`는 `Currency(Gem, 10)`, `Currency(Gem, 20)` 순서로 불린다

### 예외

- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 사이클 시작일이 `2026/12/01`처럼 `yyyy-MM-dd`가 아니면 예외 없이 `Load(Day(5))`의 새 사이클(5일 시작, 0칸)이 나온다 (이미 동작)
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 받은 칸 수가 2인데 마지막 수령일이 `abc`처럼 읽을 수 없으면 예외 없이 `Load(Day(5))`의 새 사이클(5일 시작, 0칸, `LastClaimDate` `null`)이 나온다 (이미 동작)
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 받은 칸 수가 2인데 마지막 수령일이 빈 문자열이면 예외 없이 `Load(Day(5))`의 새 사이클(5일 시작, 0칸)이 나온다 (이미 동작)
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 받은 칸 수가 0인데 마지막 수령일이 `2026-12-03`으로 저장되어 있으면 예외 없이 `Load(Day(5))`의 새 사이클(5일 시작, 0칸, `LastClaimDate` `null`)이 나온다 (이미 동작)
- [x] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 이메일이 `null`이면 `ArgumentException`을 던진다 (이미 동작)
- [x] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 이메일이 빈 문자열이면 `ArgumentException`을 던진다 (이미 동작)
- [x] [예외] `AttendanceManager.TryClaim` — 사이클 `Day(1)`·1칸·마지막 `Day(1)`에서 시계가 `Day(1)`(오늘 이미 받음)이면 `false`를 돌려주고 `ClaimedCount`는 1 그대로이며 `Save`와 `OnAttendanceChanged`는 한 번도 불리지 않는다
- [x] [예외] `AttendanceManager.TryClaim` — 새 사이클에서 같은 날 `TryClaim()`을 두 번 부르면 첫째는 `true`, 둘째는 `false`이고 `Save`는 한 번, `OnAttendanceChanged`는 한 번, `ClaimedCount`는 1이다
- [x] [예외] `AttendanceManager.Initialize` — `rewards`가 `null`이면 `ArgumentNullException`을 던진다
- [x] [예외] `AttendanceManager.Initialize` — `repository`가 `null`이면 `ArgumentNullException`을 던진다
- [x] [예외] `AttendanceManager.Initialize` — `clock`이 `null`이면 `ArgumentNullException`을 던진다
- [x] [예외] `ClaimAttendanceRewardUseCase.CanExecute` — 사이클 `Day(1)`·1칸·마지막 `Day(1)`에서 시계가 `Day(1)`(오늘 이미 받음)이면 `false`다
- [x] [예외] `ClaimAttendanceRewardUseCase.Execute` — 오늘 이미 받은 상태(사이클 `Day(1)`·1칸·마지막 `Day(1)`, 시계 `Day(1)`)에서는 `false`를 돌려주고 `addCurrency`는 불리지 않으며 `ClaimedCount`는 1 그대로이고 `Save`도 불리지 않는다
- [x] [예외] `ClaimAttendanceRewardUseCase.Execute` — 새 사이클에서 같은 날 `Execute`를 두 번 부르면 첫째는 `true`, 둘째는 `false`이고 `addCurrency`는 `Currency(Gem, 10)`으로 한 번만 불린다(이중 수령 방지)
- [x] [예외] `ClaimAttendanceRewardUseCase.Execute` — 사이클이 끝난 상태(사이클 `Day(1)`·6칸·마지막 `Day(6)`, 시계 `Day(8)`)에서는 `CanExecute()`와 `Execute()`가 모두 `false`이고 `addCurrency`는 불리지 않는다
- [x] [예외] `ClaimAttendanceRewardUseCase.Execute` — 칸을 모두 받은 상태(사이클 `Day(1)`·7칸·마지막 `Day(7)`, 시계 `Day(7)`)에서는 `false`를 돌려주고 `addCurrency`는 불리지 않는다
- [x] [예외] `ClaimAttendanceRewardUseCase` 생성자 — `attendance`가 `null`이면 `ArgumentNullException`을 던진다
- [x] [예외] `ClaimAttendanceRewardUseCase` 생성자 — `addCurrency`가 `null`이면 `ArgumentNullException`을 던진다

### 완료 조건 대조

| EditMode 완료 조건 | 맡는 시나리오 |
| --- | --- |
| Given 오늘 시작한 사이클에서, When 오늘 수령하면, Then 받은 칸 수가 1이 되고 마지막 수령일이 오늘이 된다 | [정상] `Attendance.TryClaim` — 1일에 받으면 `ClaimedCount` 1, `LastClaimDate` 1일 (기존 테스트) |
| Given 오늘 이미 받았을 때, When 같은 날 다시 수령하면, Then 실패하고 받은 칸 수는 그대로다 | [정상] `Attendance.TryClaim` — 같은 날 다시 받으면 `false`, `ClaimedCount` 1 (기존 테스트) |
| Given 테스트용 이메일의 저장소에 출석 상태를 저장했을 때, When 같은 이메일로 불러오면, Then 사이클 시작일·받은 칸 수·마지막 수령일이 같다 | [정상] `Save`→`Load` 세 값이 같다. 보강: [정상] 두 이메일 독립, [경계] 0칸 왕복, [경계] 7칸 왕복, [경계] 끝난 사이클 그대로 |
| Given 다른 이메일로 저장한 상태만 있을 때, When 테스트용 이메일로 불러오면, Then 오늘 시작하는 새 사이클(받은 칸 0)이 나온다 | [정상] 이메일 B만 저장하고 A로 `Load`하면 새 사이클. 보강: [경계] 아무것도 저장하지 않은 이메일 |
| Given 저장 값이 깨져 있을 때(날짜 형식이 틀리거나, 받은 칸이 있는데 수령일이 없음), When 불러오면, Then 예외 없이 오늘 시작하는 새 사이클이 나온다 | [예외] 사이클 시작일 형식 틀림, [예외] 마지막 수령일 읽을 수 없음(2칸), [예외] 마지막 수령일 빈 문자열(2칸). 보강: [예외] 0칸인데 수령일 있음, [경계] 받은 칸 수 8 |
| 시그니처에서 나옴 | [정상] `IReadOnlyAttendance` 구현 읽기, [예외] 저장소 생성자 `null`·빈 이메일 |
| 시그니처에서 나옴(사람이 EditMode 확인을 더하라고 정함): `AttendanceManager` | [정상] `Initialize`가 KST 날짜로 `Load`, `Get` 불러온 상태, `CanClaimToday`, `TryClaim` 성공(상태·저장·알림·저장 뒤 알림·다음 날 수령), `GetReward`. [경계] KST 자정 직전·직후, 사이클 마지막 날, 사이클이 끝난 날, 7칸 모두 받음. [예외] 오늘 이미 받음, 같은 날 두 번, `Initialize` 인자 `null` 3개 |
| 시그니처에서 나옴(위와 같음): `ClaimAttendanceRewardUseCase` | [정상] `CanExecute`, `Execute`(1일차·3일차 보상, `TryClaim` 뒤 재화 더하기, 수령 뒤 `CanExecute` `false`). [경계] 7일차 보상, 날짜가 바뀐 뒤 재수령. [예외] 이미 받음(`CanExecute`·`Execute`), 같은 날 두 번, 사이클 끝, 칸 모두 받음, 생성자 `null` 2개 |

## Play로 확인

- [ ] Given 오늘 받지 않은 계정으로 팝업을 열었을 때, Then 다음 칸에 `Highlight`가 켜지고, `ClaimButton`은 누를 수 있고 `Label`은 "보상 수령", `MessageText`는 "오늘 출석 보상을 받으세요."이다.
- [ ] Given 받지 않은 1일차 상태에서, When `ClaimButton`을 누르면, Then HUD의 젬이 10 늘고, 1칸에 `Check`가 켜지고, `ClaimButton`은 누를 수 없고 `Label`은 "수령 완료", `MessageText`는 "내일 다시 와 주세요."가 되며, 팝업은 닫히지 않고 `Confetti`가 잠깐 보인다.
- [ ] Given 오늘 받은 뒤, When Play를 멈추고 다시 시작해 같은 계정으로 들어오면, Then 받은 칸과 수령 완료 상태가 그대로이고 재화가 다시 더해지지 않는다.
- [ ] Given 계정 A가 오늘 받았을 때, When 계정 B로 로그인해 팝업을 열면, Then 계정 B는 받지 않은 상태로 보인다.
- [ ] Given 로그인하지 않은 상태로 `GameScene`을 열면, Then 다른 매니저와 같이 `LoginScene`으로 이동한다.
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

## 자율 루프 STOP (해결됨: 사람이 Manager·UseCase 시나리오 추가 후 Red 재시작 지시)

- 일시: 2026-12-08
- 단계: Red
- 이유: `tests_added`가 15개로 시나리오 개수 17과 다름. 시나리오 17개 중 2개(`Attendance.TryClaim` 두 건)는 기존 `AttendanceTests`로 충족한다고 표시되어 새 테스트를 만들지 않았고, 새 테스트 15개는 모두 처음부터 통과함(`passed_already_working` 15, `fail_*` 0). 컴파일 오류와 lint 경고는 없음.
- 마지막 JSON:

```json
{
  "step": "red",
  "status": "STOP",
  "issue": 2,
  "tests_added": 15,
  "fail_not_implemented": 0,
  "fail_behavior_missing": 0,
  "fail_other": 0,
  "passed_already_working": 15,
  "passed_unmarked": 0,
  "other_failures": [],
  "unmarked_passes": [],
  "changed_files": [
    "Assets/02.Scripts/Outgame/Attendance/2.UseCase.meta",
    "Assets/02.Scripts/Outgame/Attendance/2.UseCase/ClaimAttendanceRewardUseCase.cs",
    "Assets/02.Scripts/Outgame/Attendance/2.UseCase/ClaimAttendanceRewardUseCase.cs.meta",
    "Assets/02.Scripts/Outgame/Attendance/3.Manager/AttendanceManager.cs",
    "Assets/02.Scripts/Outgame/Attendance/4.Domain/Attendance.cs",
    "Assets/02.Scripts/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs",
    "Assets/02.Scripts/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs.meta",
    "Assets/02.Scripts/Tests/Editor/AttendanceTests.cs",
    "Assets/02.Scripts/Tests/Editor/PlayerPrefsAttendanceRepositoryTests.cs",
    "Assets/02.Scripts/Tests/Editor/PlayerPrefsAttendanceRepositoryTests.cs.meta",
    "Assets/02.Scripts/UI/Attendance/UI_AttendancePopup.cs",
    "Assets/02.Scripts/UI/Attendance/UI_AttendanceSlot.cs"
  ],
  "stop_reason": "tests_added(15)가 scenario_count(17)와 다름"
}
```

- 다음에 할 일: 사람이 정할 것. (1) 시나리오 2개가 기존 `AttendanceTests`를 가리키므로 `scenario_count`를 새 테스트 기준 15로 보는 것이 맞는지, (2) 새 테스트 15개가 모두 처음부터 통과하므로 `AttendanceManager`·`ClaimAttendanceRewardUseCase`·팝업 쪽에 Green으로 구현할 EditMode 시나리오가 없는 상태인데 이슈 2의 핵심(매니저 상태, UseCase)을 EditMode로 확인할 시나리오를 더할지.

| 단계 | 결과 |
| --- | --- |
| 시나리오 | OK(시나리오 17개, 이미 동작 15개) |
| Red | STOP(tests_added 15 ≠ scenario_count 17) |
| Green | 돌리지 않음 |
| 검증 | 돌리지 않음 |
| Refactor | 돌리지 않음 |
| 커밋 | 하지 않음 |

## 자율 루프 결과

### 이슈 2. 오늘 출석 보상 수령과 저장 — 완료(EditMode 범위)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 처음 17개 확정 → Red STOP 뒤 사람이 Manager·UseCase 시나리오 33개를 더함(새 테스트가 필요한 시나리오 48개, 기존 `AttendanceTests`가 맡은 2개 제외) |
| Red | OK | 처음 15개는 모두 처음부터 통과(이미 동작) → 재실행에서 새 테스트 33개 모두 실패(구현 없음 33) |
| Green | OK | 1번째 시도에 통과, 이슈 2 실패 33 → 0 |
| 검증 | OK | EditMode 완료 조건 5/5 충족, 가짜 구현 없음 |
| Refactor | OK | 1개 고침(`AttendanceManager`의 KST 오늘 날짜 계산 중복), 테스트 97개 유지 |
| 커밋 | OK | 이 커밋 |

#### Play로 확인 (사람이 볼 것)

- [ ] Given 오늘 받지 않은 계정으로 팝업을 열었을 때, Then 다음 칸에 `Highlight`가 켜지고, `ClaimButton`은 누를 수 있고 `Label`은 "보상 수령", `MessageText`는 "오늘 출석 보상을 받으세요."이다.
  - 할 일: 받지 않은 계정으로 GameScene에서 AttendanceButton을 눌러 팝업을 연다.
  - 보여야 할 것: 다음 칸에 Highlight, ClaimButton 활성, Label '보상 수령', MessageText '오늘 출석 보상을 받으세요.'
  - 코드 준비: 화면 연결 필요
- [ ] Given 받지 않은 1일차 상태에서, When `ClaimButton`을 누르면, Then HUD의 젬이 10 늘고, 1칸에 `Check`가 켜지고, `ClaimButton`은 누를 수 없고 `Label`은 "수령 완료", `MessageText`는 "내일 다시 와 주세요."가 되며, 팝업은 닫히지 않고 `Confetti`가 잠깐 보인다.
  - 할 일: 받지 않은 1일차 상태에서 ClaimButton을 누른다.
  - 보여야 할 것: 젬 +10, 1칸 Check, 버튼 비활성, Label '수령 완료', MessageText '내일 다시 와 주세요.', Confetti 잠깐
  - 코드 준비: 화면 연결 필요
- [ ] Given 오늘 받은 뒤, When Play를 멈추고 다시 시작해 같은 계정으로 들어오면, Then 받은 칸과 수령 완료 상태가 그대로이고 재화가 다시 더해지지 않는다.
  - 할 일: 오늘 받은 뒤 Play를 멈추고 다시 시작해 같은 계정으로 팝업을 연다.
  - 보여야 할 것: 1칸 Check, 버튼 비활성, '수령 완료' 유지, 젬이 다시 늘지 않음
  - 코드 준비: 화면 연결 필요
- [ ] Given 계정 A가 오늘 받았을 때, When 계정 B로 로그인해 팝업을 열면, Then 계정 B는 받지 않은 상태로 보인다.
  - 할 일: 계정 A로 수령한 뒤 계정 B로 로그인해 팝업을 연다.
  - 보여야 할 것: B에게 Highlight, ClaimButton '보상 수령'
  - 코드 준비: 화면 연결 필요
- [ ] Given 로그인하지 않은 상태로 `GameScene`을 열면, Then 다른 매니저와 같이 `LoginScene`으로 이동한다.
  - 할 일: 로그인하지 않은 채 GameScene을 직접 열고 Play한다.
  - 보여야 할 것: Console에 AttendanceManager 경고, LoginScene으로 이동
  - 코드 준비: 됨
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.
  - 할 일: Unity Editor에서 스크립트를 다시 컴파일한다.
  - 보여야 할 것: Console에 컴파일 오류 없음
  - 코드 준비: 됨

#### 메모

- `UI_AttendancePopup`(`Refresh`, `OnClaimClicked`, `OnDestroy`)과 `UI_AttendanceSlot.SetState`는 Red에서 만든 stub(`NotImplementedException`)이다. 화면 연결 단계에서 채워야 한다.
- 시그니처 변경(`AttendanceManager.Initialize` 주입, UseCase 생성자 주입)이 `prd.md` ADR-2·ADR-6의 「매니저는 가짜 시계로 테스트할 수 없다」 문장과 어긋난다. `prd.md`와 이슈 4의 「Play로 확인(OS 날짜를 바꿔 확인한다)」 문구를 나중에 갱신해야 한다.
- 로그인하지 않은 경로(`AttendanceManager.Awake`)는 `_repository`를 채우지 않아 `LoadScene` 사이에 `TryClaim`이 불리면 NRE가 날 수 있다. 기존 `CurrencyManager`·`UpgradeManager`와 같은 패턴이라 이번 이슈에서는 고치지 않았다.
