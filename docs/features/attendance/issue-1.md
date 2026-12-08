# 이슈 1. 출석 팝업 열고 닫기와 7일 보상 표시

- 기준 문서: `issues.md`(이슈 1), `prd.md`
- 상태: 구현 완료(EditMode 테스트 통과, Play 확인 완료)

## 정한 것

- ADR-9 TODO: 보상 테이블에는 골드(`Gold`)와 젬(`Gem`)만 허용한다. 다른 재화가 있으면 테이블 검사에서 예외를 던진다.
- 테이블 검사는 도메인 클래스 `AttendanceRewards`의 생성자에서 한다. `AttendanceManager.Awake`는 이 클래스를 만들기만 한다. `Upgrade`가 생성자에서 `UpgradeSpec`을 검사하는 것과 같은 모양이고, 검사와 보상 계산을 EditMode 테스트로 확인하기 위해서다.
- 문서와 다른 곳(PRD는 고치지 않는다):
  - `AttendanceRewards`는 PRD ADR-6 구조 표와 ADR-9에 없는 새 타입이다. ADR-9의 "`AttendanceManager`가 `Awake`에서 검사한다"는 "`Awake`에서 `AttendanceRewards`를 만들어 검사한다"로 읽는다.
  - 테스트에서 줄을 만들기 위해 이미 커밋된 `AttendanceRewardSpec`에 생성자를 더한다.
  - ADR-6의 매니저 로그인 확인은 이슈 2에서 넣는다.
- ADR-11: 이미 놓인 `--- UI ---/UI_AttendancePopup` 인스턴스(Screen Space Overlay, Sorting Order 10)를 그대로 쓰고, HUD와 같은 Canvas Scaler를 덧붙인다(`prd.md` ADR-11).
- 구현 중 바꾼 시그니처: 프리팹의 `Day` 글자는 넘치는 줄을 `Amount`로 보내도록 연결되어 있어(TMP Linked overflow) `Amount`에 직접 쓴 글자는 지워진다. 그래서 `UI_AttendanceSlot`은 `_amountText` 없이 `Day`에 "N일차\n+금액" 두 줄을 적고, 둘째 줄이 `Amount`에 나온다. 프리팹 설정은 바꾸지 않는다.

## 시그니처

#### `Assets/02.Scripts/Outgame/Attendance/4.Domain/AttendanceRewardSpec.cs` (고침)

`[Serializable] public class AttendanceRewardSpec`: 출석 보상 한 칸의 기획 값. 기존 필드와 프로퍼티(`CurrencyType`, `Amount`)는 그대로 두고 생성자만 더한다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 생성자 | `AttendanceRewardSpec()` | 없음. Unity 직렬화와 Inspector의 줄 추가용이다 |
| 생성자 | `AttendanceRewardSpec(CurrencyType currencyType, double amount)` | 검사하지 않는다. 검사는 `AttendanceRewards`가 맡는다 |

#### `Assets/02.Scripts/Outgame/Attendance/4.Domain/AttendanceRewards.cs` (새로 만듦)

`public class AttendanceRewards`: 검사를 통과한 7일 보상 목록을 들고, 일차별 보상을 `Currency`로 돌려준다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 생성자 | `AttendanceRewards(IReadOnlyList<AttendanceRewardSpec> specs)` | `specs`가 null이면 `ArgumentNullException`. 줄 수가 `Attendance.CycleDays`(7)가 아니거나, null 줄이 있거나, 재화가 `Gold`·`Gem`이 아니거나, 금액이 유한한 양수가 아니면(0, 음수, NaN, 무한대) `ArgumentException`. 메시지에 몇 일차가 왜 틀렸는지 적는다 |
| 메서드 | `Currency GetReward(int day)` | `day`가 1 미만이거나 7 초과면 `ArgumentOutOfRangeException` |

#### `Assets/02.Scripts/Outgame/Attendance/3.Manager/AttendanceManager.cs` (새로 만듦)

`public class AttendanceManager : SingletonBehaviour<AttendanceManager>`: 출석 보상 테이블을 받아 검사하고 보상을 내놓는다. 이 이슈에서는 출석 상태를 들지 않는다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 필드 | `[SerializeField] private AttendanceRewardTableSO _rewardTable` | — |
| Unity 메서드 | `protected override void Awake()` | `_rewardTable`이 연결되지 않았으면 `InvalidOperationException`. 테이블이 틀렸으면 `AttendanceRewards` 생성자의 `ArgumentException`이 그대로 올라간다 |
| 메서드 | `Currency GetReward(int day)` | `AttendanceRewards.GetReward`와 같다 |

#### `Assets/02.Scripts/UI/Attendance/UI_AttendanceSlot.cs` (새로 만듦)

`public class UI_AttendanceSlot : MonoBehaviour`: 팝업의 칸 하나(`Day`, `Amount`, `Coin`)를 채운다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 필드 | `[SerializeField] private TextMeshProUGUI _dayText` / `[SerializeField] private Image _coinImage` | — |
| 메서드 | `void SetReward(int day, Currency reward, Sprite icon)` | 검사하지 않는다. `Day`에 "N일차\n+금액"(`ToFormattedString`)을 적어 둘째 줄이 `Amount`에 나오게 하고, 아이콘을 넣는다 |

#### `Assets/02.Scripts/UI/Attendance/UI_AttendancePopup.cs` (새로 만듦)

`public class UI_AttendancePopup : MonoBehaviour`: 팝업을 열고 닫으며, 7칸에 테이블 보상을 채운다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 필드 | `[SerializeField] private Button _closeButton` / `[SerializeField] private UI_AttendanceSlot[] _slots` / `[SerializeField] private Sprite _goldIcon`, `_gemIcon` | — |
| Unity 메서드 | `private void Start()` | `_slots` 길이가 7이 아니면 `InvalidOperationException`. 정상이면 `AttendanceManager.GetReward(1~7)`로 칸을 채우고 닫기 버튼을 연결한다 |
| 메서드 | `void Open()` / `void Close()` | 없음. 팝업 오브젝트를 켜고 끈다 |

#### `Assets/02.Scripts/UI/Attendance/UI_AttendanceButton.cs` (새로 만듦)

`public class UI_AttendanceButton : MonoBehaviour`: HUD의 `AttendanceButton`을 누르면 팝업을 연다. 이 이슈에서는 열기만 한다(`RedDot`과 자동 팝업은 이슈 3).

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 필드 | `[SerializeField] private Button _button` / `[SerializeField] private UI_AttendancePopup _popup` | — |
| Unity 메서드 | `private void Start()` / `private void OnDestroy()` | 없음. 버튼 리스너를 등록하고 해제한다 |

#### 테스트 파일

| 파일 | 클래스 | 대상 | 새로 만듦 / 더함 |
| --- | --- | --- | --- |
| `Assets/02.Scripts/Tests/Editor/AttendanceRewardsTests.cs` | `AttendanceRewardsTests` | `AttendanceRewards`, `AttendanceRewardSpec` 생성자 | 새로 만듦 |

- 기존 `AttendanceTests`는 `Attendance` 엔티티와 `KstCalendar`를 확인하는 테스트라 대상이 달라 새 파일로 만든다.

## 테스트 시나리오

대상은 EditMode에서 만들 수 있는 `AttendanceRewardSpec`과 `AttendanceRewards`다. 아래에서 "기획 테이블"은 1~7일차 젬 10 / 젬 20 / 골드 10,000 / 젬 30 / 젬 40 / 골드 20,000 / 젬 50 일곱 줄을 말한다.

### 정상

- [x] [정상] `AttendanceRewardSpec` 생성자 — `(Gem, 10)`으로 만들면 `CurrencyType`은 `Gem`, `Amount`는 10이다
- [x] [정상] `AttendanceRewards` 생성자 — 기획 테이블 일곱 줄이면 예외 없이 만들어진다
- [x] [정상] `AttendanceRewards.GetReward` — 기획 테이블에서 2일차면 `Currency(Gem, 20)`을 돌려준다
- [x] [정상] `AttendanceRewards.GetReward` — 기획 테이블에서 3일차면 `Currency(Gold, 10000)`을 돌려준다(골드 줄도 종류와 금액이 그대로 나온다)

### 경계

- [x] [경계] `AttendanceRewards.GetReward` — 기획 테이블에서 1일차(첫 칸)면 `Currency(Gem, 10)`을 돌려준다
- [x] [경계] `AttendanceRewards.GetReward` — 기획 테이블에서 7일차(마지막 칸)면 `Currency(Gem, 50)`을 돌려준다
- [x] [경계] `AttendanceRewards.GetReward` — 0일차면 `ArgumentOutOfRangeException`을 던진다
- [x] [경계] `AttendanceRewards.GetReward` — 8일차면 `ArgumentOutOfRangeException`을 던진다
- [x] [경계] `AttendanceRewards` 생성자 — 6줄이면 `ArgumentException`을 던진다
- [x] [경계] `AttendanceRewards` 생성자 — 8줄이면 `ArgumentException`을 던진다
- [x] [경계] `AttendanceRewards` 생성자 — 7줄 가운데 한 줄의 금액이 0이면 `ArgumentException`을 던진다
- [x] [경계] `AttendanceRewards` 생성자 — 7줄이 모두 골드 1이면 예외 없이 만들어진다(재화 한 종류만, 가장 작은 정수 금액도 허용)

### 예외

- [x] [예외] `AttendanceRewards` 생성자 — `specs`가 null이면 `ArgumentNullException`을 던진다
- [x] [예외] `AttendanceRewards` 생성자 — 빈 목록이면 `ArgumentException`을 던진다
- [x] [예외] `AttendanceRewards` 생성자 — 3일차 줄이 null이면 `ArgumentException`을 던지고 메시지에 "3일차"가 있다
- [x] [예외] `AttendanceRewards` 생성자 — 4일차 재화가 `Ruby`면 `ArgumentException`을 던지고 메시지에 "4일차"가 있다
- [x] [예외] `AttendanceRewards` 생성자 — 재화가 `CurrencyType.Count`인 줄이 있으면 `ArgumentException`을 던진다
- [x] [예외] `AttendanceRewards` 생성자 — 금액이 -10인 줄이 있으면 `ArgumentException`을 던진다
- [x] [예외] `AttendanceRewards` 생성자 — 금액이 `double.NaN`인 줄이 있으면 `ArgumentException`을 던진다
- [x] [예외] `AttendanceRewards` 생성자 — 금액이 `double.PositiveInfinity`인 줄이 있으면 `ArgumentException`을 던진다

### 완료 조건 대조

이슈 1에는 EditMode 테스트 완료 조건이 없다. 위 시나리오는 모두 시그니처에서 나왔다. 다만 아래 「Play로 확인」 조건 하나는 그 판정 규칙을 도메인 시나리오가 먼저 확인한다.

| 완료 조건 | 맡는 시나리오 |
| --- | --- |
| (EditMode 완료 조건 없음) | — |
| 「Play로 확인」 Given 보상 테이블이 7줄이 아니거나 금액이 0 이하일 때, When Play를 시작하면, Then `AttendanceManager.Awake`가 예외를 던진다 | 판정 규칙: [경계] 6줄·8줄·금액 0, [예외] 금액 -10. `Awake`에서 실제로 던지는지는 Play로 확인한다 |
| 시그니처에서 나옴 | 나머지 시나리오 전부 |

## Play로 확인

- [x] Given `GameScene`에 들어와 팝업이 닫혀 있을 때, When HUD의 `AttendanceButton`을 누르면, Then `UI_AttendancePopup`이 나타난다.
- [x] Given 팝업이 열려 있을 때, When `CloseButton`을 누르면, Then 팝업이 사라진다.
- [x] Given 팝업이 열려 있을 때, Then 1~7칸의 `Day`는 "N일차", `Amount`는 "+금액"(테이블 값)이고, `Coin` 아이콘은 골드 칸이면 골드, 젬 칸이면 젬 아이콘이다. 프리팹에 적혀 있던 100 골드·5 젬은 보이지 않는다.
- [x] Given 1080×2400 세로 화면에서, When 팝업을 열면, Then 팝업이 HUD 위에 그려지고 화면 밖으로 잘리지 않는다.
- [x] Given 보상 테이블이 7줄이 아니거나 금액이 0 이하일 때, When Play를 시작하면, Then `AttendanceManager.Awake`가 예외를 던지고 Console에 이유가 나온다.
- [x] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.
