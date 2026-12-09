# 이슈 1. 수동 클릭으로 피버 게이지 채우기

- 기준 문서: `issues.md`(이슈 1), `prd.md`
- 상태: 시나리오 확정

## 시그니처

#### `Assets/02.Scripts/Outgame/Fever/4.Domain/FeverSpec.cs` (새로 만듦)

`[Serializable] public class FeverSpec`: 피버 기획 값 한 줄. Inspector에서 채우고 코드에서는 읽기만 한다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 필드 | `[SerializeField] private int _requiredClicks`, `[SerializeField] private float _durationSeconds`, `[SerializeField] private double _damageMultiplier` | — |
| 생성자 | `FeverSpec()` (Unity 직렬화용 빈 생성자) | — |
| 생성자 | `FeverSpec(int requiredClicks, float durationSeconds, double damageMultiplier)` (테스트용) | 검사하지 않고 그대로 담는다. 검사는 `Fever` 생성자가 맡는다 |
| 프로퍼티 | `int RequiredClicks { get; }`, `float DurationSeconds { get; }`, `double DamageMultiplier { get; }` | — |

#### `Assets/02.Scripts/Outgame/Fever/4.Domain/FeverSpecSO.cs` (새로 만듦)

`[CreateAssetMenu(fileName = "FeverSpec", menuName = "Capybara Clicker/Fever Spec")] public class FeverSpecSO : ScriptableObject`: 피버 기획 값 하나를 담는 에셋. 에셋은 `Assets/08.Data/FeverSpec.asset`(100 / 15 / 2).

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 필드 | `[SerializeField] private FeverSpec _spec` | — |
| 프로퍼티 | `FeverSpec Spec { get; }` | — |

#### `Assets/02.Scripts/Outgame/Fever/4.Domain/IReadOnlyFever.cs` (새로 만듦)

`public interface IReadOnlyFever`: 피버 상태를 읽기만 하는 약속. 게이지는 `FeverManager.TryCharge`로만 채운다.

| 멤버 | 시그니처 |
| --- | --- |
| 프로퍼티 | `int ChargedClicks { get; }` |
| 프로퍼티 | `int RequiredClicks { get; }` |
| 프로퍼티 | `float GaugeRatio { get; }` |
| 프로퍼티 | `int GaugePercent { get; }` |
| 프로퍼티 | `bool IsActive { get; }` |
| 프로퍼티 | `double DamageMultiplier { get; }` |

#### `Assets/02.Scripts/Outgame/Fever/4.Domain/Fever.cs` (새로 만듦)

`public class Fever : IReadOnlyFever`: 기획 값과 채운 클릭 수를 들고 게이지 규칙을 맡는 엔티티.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 생성자 | `Fever(FeverSpec spec)`: 클릭 0, 꺼짐으로 시작 | `spec`이 null이면 `ArgumentNullException`. `RequiredClicks <= 0`, `!(DurationSeconds > 0)`, `!(DamageMultiplier > 1)`이면 `ArgumentException`(NaN도 걸리도록 부정형으로 비교). 메시지에 어느 값이 왜 틀렸는지 적는다 |
| 메서드 | `bool TryCharge()` | `ChargedClicks`가 이미 `RequiredClicks`면 `false`를 돌려주고 상태는 그대로 |
| 프로퍼티 | `int ChargedClicks { get; }` | — |
| 프로퍼티 | `int RequiredClicks { get; }`: `spec.RequiredClicks` | — |
| 프로퍼티 | `float GaugeRatio { get; }`: `ChargedClicks / RequiredClicks` (0~1) | — |
| 프로퍼티 | `int GaugePercent { get; }`: `ChargedClicks * 100 / RequiredClicks` 정수 나눗셈(내림) | — |
| 프로퍼티 | `bool IsActive { get; }`: 이 이슈에서는 항상 `false` | — |
| 프로퍼티 | `double DamageMultiplier { get; }`: 이 이슈에서는 항상 1 | — |

#### `Assets/02.Scripts/Outgame/Fever/3.Manager/FeverManager.cs` (새로 만듦)

`public class FeverManager : SingletonBehaviour<FeverManager>`: `Fever`를 유일하게 들고, 게이지 충전을 받아 알리는 매니저. 저장소와 계정 확인은 없다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 인스펙터 필드 | `[SerializeField] private FeverSpecSO _spec` | — |
| Unity 메서드 | `protected override void Awake()`: `base.Awake()` → `_spec` 확인 → `new Fever(_spec.Spec)` | `_spec`이 비었으면 `InvalidOperationException`. 기획 값이 틀리면 `Fever` 생성자의 `ArgumentException`이 그대로 나간다 |
| 프로퍼티 | `IReadOnlyFever Fever { get; }` | — |
| 메서드 | `bool TryCharge()` | `Fever.TryCharge()`가 `false`면 `false`를 돌려주고 알리지 않는다. 성공하면 `OnFeverGaugeChanged`를 낸다 |
| 이벤트 | `event Action OnFeverGaugeChanged` | — |

#### `Assets/02.Scripts/Ingame/Capybara/Capybara.cs` (고침)

`Hit(double damage, Vector2 hitPosition, ClickType clickType)` 시그니처는 그대로다.

- 피드백 재생 뒤에 `clickType == ClickType.Manual`이면 `FeverManager.Instance.TryCharge()`를 부르는 단계를 맨 끝에 더한다(ADR-6 ④단계).

#### `Assets/02.Scripts/UI/Fever/UI_FeverGauge.cs` (새로 만듦)

`public class UI_FeverGauge : MonoBehaviour`: 피버 게이지의 채움과 퍼센트를 매니저 알림에 맞춰 보여 주는 UI.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 인스펙터 필드 | `[SerializeField] private Image _fill`, `[SerializeField] private TextMeshProUGUI _percentText`, `[SerializeField] private RectTransform _banner` | — |
| Unity 메서드 | `private void Start()`: `OnFeverGaugeChanged` 구독 → 처음 표시(`Fill`, `Percent`, 배너 끔) | — |
| Unity 메서드 | `private void OnDestroy()`: 구독 해제 | `FeverManager.Instance`가 null이면 아무것도 하지 않는다(`UI_Currency`와 같음) |
| 메서드 | `private void Refresh()`: `_fill.fillAmount = GaugeRatio`, `_percentText.text = "{GaugePercent}%"` | — |

#### 테스트 파일

| 파일 | 클래스 | 대상 | 새로 만듦 / 더함 |
| --- | --- | --- | --- |
| `Assets/02.Scripts/Tests/Editor/FeverTests.cs` | `FeverTests` | `Fever`(생성자 검사, `TryCharge`, 게이지 값) | 새로 만듦 |

`FeverManager`, `Capybara`, `UI_FeverGauge`는 MonoBehaviour라 EditMode 테스트 대상이 아니며 Play로 확인한다.

## 테스트 시나리오

따로 적지 않으면 기획 값은 `FeverSpec(100, 15f, 2)`이다.

### 정상

- [x] [정상] `Fever 생성자` — 기획 값(100 / 15 / 2)으로 만들면 `ChargedClicks` 0, `RequiredClicks` 100, `GaugeRatio` 0, `GaugePercent` 0, `IsActive` false, `DamageMultiplier` 1이다
- [x] [정상] `Fever.TryCharge` — 새 `Fever`에서 한 번 부르면 `true`를 돌려주고 `ChargedClicks` 1, `GaugeRatio` 0.01, `GaugePercent` 1이다
- [x] [정상] `Fever.TryCharge` — 새 `Fever`에서 50번 부르면 50번 모두 `true`이고 `ChargedClicks` 50, `GaugeRatio` 0.5, `GaugePercent` 50이다
- [x] [정상] `IReadOnlyFever` — 3번 채운 `Fever`를 `IReadOnlyFever`로 읽으면 `ChargedClicks` 3, `RequiredClicks` 100, `GaugeRatio` 0.03, `GaugePercent` 3, `IsActive` false, `DamageMultiplier` 1이다

### 경계

- [x] [경계] `Fever.TryCharge` — 99번 채운 `Fever`에서 한 번 더 부르면 `true`를 돌려주고 `ChargedClicks` 100, `GaugeRatio` 1, `GaugePercent` 100이다
- [x] [경계] `Fever.TryCharge` — 100번 채운 `Fever`에서 한 번 더 부르면 `false`를 돌려주고 `ChargedClicks` 100, `GaugeRatio` 1, `GaugePercent` 100 그대로다
- [x] [경계] `Fever.GaugePercent` — 기획 값 `FeverSpec(3, 15f, 2)`에서 1번 채우면 33, 2번 채우면 66(내림), 3번 채우면 100이다
- [x] [경계] `Fever 생성자` — 필요 클릭 수가 최솟값 1인 `FeverSpec(1, 15f, 2)`로 만들 수 있고, 한 번 채우면 `TryCharge`가 `true`, `GaugePercent` 100이며 다음 `TryCharge`는 `false`다
- [x] [경계] `Fever 생성자` — 피버 시간이 0보다 조금 큰 0.01, 배율이 1보다 조금 큰 1.01인 `FeverSpec(100, 0.01f, 1.01)`로 예외 없이 만들 수 있다

### 예외

- [x] [예외] `Fever 생성자` — `spec`이 null이면 `ArgumentNullException`이 난다
- [x] [예외] `Fever 생성자` — 필요 클릭 수가 0인 `FeverSpec(0, 15f, 2)`이면 `ArgumentException`이 난다
- [x] [예외] `Fever 생성자` — 필요 클릭 수가 -1인 `FeverSpec(-1, 15f, 2)`이면 `ArgumentException`이 난다
- [x] [예외] `Fever 생성자` — 피버 시간이 0인 `FeverSpec(100, 0f, 2)`이면 `ArgumentException`이 난다
- [x] [예외] `Fever 생성자` — 피버 시간이 -1인 `FeverSpec(100, -1f, 2)`이면 `ArgumentException`이 난다
- [x] [예외] `Fever 생성자` — 피버 시간이 NaN인 `FeverSpec(100, float.NaN, 2)`이면 `ArgumentException`이 난다
- [x] [예외] `Fever 생성자` — 배율이 1인 `FeverSpec(100, 15f, 1)`이면 `ArgumentException`이 난다
- [x] [예외] `Fever 생성자` — 배율이 0.5인 `FeverSpec(100, 15f, 0.5)`이면 `ArgumentException`이 난다
- [x] [예외] `Fever 생성자` — 배율이 NaN인 `FeverSpec(100, 15f, double.NaN)`이면 `ArgumentException`이 난다

### 완료 조건 대조

| EditMode 완료 조건 | 맡는 시나리오 |
| --- | --- |
| Given 기획 값(100 / 15 / 2)으로 만든 `Fever`, When 아무것도 하지 않으면, Then `ChargedClicks` 0, `GaugeRatio` 0, `GaugePercent` 0, `IsActive` false, `DamageMultiplier` 1이다. | [정상] `Fever 생성자` — 기획 값(100 / 15 / 2)으로 만들면 … |
| Given 새 `Fever`, When `TryCharge`를 한 번 부르면, Then `true`를 돌려주고 `ChargedClicks` 1, `GaugeRatio` 0.01, `GaugePercent` 1이다. | [정상] `Fever.TryCharge` — 새 `Fever`에서 한 번 부르면 … |
| Given 99번 채운 `Fever`, When `TryCharge`를 부르면, Then `true`를 돌려주고 `ChargedClicks` 100, `GaugeRatio` 1, `GaugePercent` 100이다. | [경계] `Fever.TryCharge` — 99번 채운 `Fever`에서 … |
| Given 100번 채운 `Fever`, When `TryCharge`를 부르면, Then `false`를 돌려주고 `ChargedClicks`는 100 그대로다. | [경계] `Fever.TryCharge` — 100번 채운 `Fever`에서 … |
| Given 필요 클릭 수가 3인 기획 값, When 한 번 채우면, Then `GaugePercent`는 33(내림)이다. | [경계] `Fever.GaugePercent` — 기획 값 `FeverSpec(3, 15f, 2)`에서 … |
| Given 기획 값이 null일 때, When `Fever`를 만들면, Then `ArgumentNullException`이 난다. | [예외] `Fever 생성자` — `spec`이 null이면 … |
| Given 필요 클릭 수가 0 또는 -1, 피버 시간이 0 또는 NaN, 배율이 1 또는 NaN인 기획 값, When `Fever`를 만들면, Then 각각 `ArgumentException`이 난다. | [예외] 필요 클릭 수 0, -1 / 피버 시간 0, NaN / 배율 1, NaN 여섯 개 |
| (시그니처에서 나옴) | [정상] 50번 채우기, [정상] `IReadOnlyFever`로 읽기, [경계] 필요 클릭 수 1, [경계] 0.01초·배율 1.01, [예외] 피버 시간 -1, [예외] 배율 0.5 |

## Play로 확인

- [ ] Given 로그인해 `GameScene`에 들어왔을 때, Then `Fill`은 비어 있고 `Percent`는 "0%", `Banner`는 꺼져 있다.
- [ ] Given 게이지가 0%일 때, When 카피바라를 수동으로 N번 누르면, Then `Fill`이 N/100만큼 차고 `Percent`가 "N%"가 된다.
- [ ] Given 게이지가 N%일 때, When 오리 자동 공격이 카피바라를 때리면, Then 게이지와 `Percent`는 바뀌지 않는다.
- [ ] Given 게이지가 N%일 때, When 카피바라 밖을 누르면, Then 게이지는 바뀌지 않는다.
- [ ] Given 100%까지 채웠을 때, When 더 누르면, Then 게이지는 100%에 머문다(피버 시작은 이슈 2).
- [ ] Given 게이지를 채운 뒤, When Play를 멈추고 다시 시작하면, Then 게이지는 0%부터 시작한다(저장하지 않음).
- [ ] Given `FeverManager`에 `FeverSpecSO`가 비어 있거나 기획 값이 잘못됐을 때, When Play를 시작하면, Then `FeverManager.Awake`에서 예외가 나고 Console에 이유가 나온다.
- [ ] Given 1080×2400 세로 화면에서, Then 게이지가 HUD 안에서 잘리지 않고 `Percent`가 `LilitaOne SDF` 글꼴로 보인다.
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

## 자율 루프 결과

### 이슈 1. 수동 클릭으로 피버 게이지 채우기

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 사람이 확정한 문서 사용(788e461). 시나리오 18개, 이미 동작 0개 |
| Red | OK | 실패 18개(구현 없음 18, 동작 없음 0) |
| Green | OK | 1번째 시도에 통과, 전체 200개 통과 |
| 검증 | OK | EditMode 완료 조건 7/7 충족 |
| Refactor | OK | 고친 것 0개, 테스트 200개 유지 |

#### Play로 확인 (사람이 볼 것)

Green은 테스트가 부르는 멤버만 채우므로 `FeverManager`(`Fever`, `Awake`, `TryCharge`), `UI_FeverGauge`(`Start`, `OnDestroy`, `Refresh`), `FeverSpecSO.Spec`은 아직 stub이고, `Capybara.Hit`에는 충전 단계가 아직 없다. 아래 "화면 연결 필요" 항목은 이 코드와 씬 연결(`FeverManager` 배치, `FeverSpec.asset` 생성, `UI_FeverGauge` 필드 연결)을 마친 뒤 본다.

- [ ] Given 로그인해 `GameScene`에 들어왔을 때, Then `Fill`은 비어 있고 `Percent`는 "0%", `Banner`는 꺼져 있다.
  - 할 일: 로그인 후 GameScene에 들어가 HUD의 UI_FeverGauge를 본다
  - 보여야 할 것: Fill이 비어 있고 Percent가 "0%"이며 Banner가 꺼져 있다
  - 코드 준비: 화면 연결 필요
- [ ] Given 게이지가 0%일 때, When 카피바라를 수동으로 N번 누르면, Then `Fill`이 N/100만큼 차고 `Percent`가 "N%"가 된다.
  - 할 일: 카피바라를 N번(예: 5번) 누른다
  - 보여야 할 것: Fill이 N/100만큼 차고 Percent가 "N%"로 바뀐다
  - 코드 준비: 화면 연결 필요
- [ ] Given 게이지가 N%일 때, When 오리 자동 공격이 카피바라를 때리면, Then 게이지와 `Percent`는 바뀌지 않는다.
  - 할 일: 카피바라를 건드리지 않고 오리가 몇 번 때리는 동안 지켜본다
  - 보여야 할 것: Fill과 Percent가 그대로다
  - 코드 준비: 화면 연결 필요
- [ ] Given 게이지가 N%일 때, When 카피바라 밖을 누르면, Then 게이지는 바뀌지 않는다.
  - 할 일: 카피바라 밖의 빈 배경을 누른다
  - 보여야 할 것: Fill과 Percent가 그대로다
  - 코드 준비: 화면 연결 필요
- [ ] Given 100%까지 채웠을 때, When 더 누르면, Then 게이지는 100%에 머문다(피버 시작은 이슈 2).
  - 할 일: FeverSpec.asset 값을 잠시 줄여 빠르게 100%까지 채우고 더 누른다
  - 보여야 할 것: Fill이 가득 찬 채 Percent가 "100%"로 머문다
  - 코드 준비: 화면 연결 필요
- [ ] Given 게이지를 채운 뒤, When Play를 멈추고 다시 시작하면, Then 게이지는 0%부터 시작한다(저장하지 않음).
  - 할 일: 게이지를 채운 뒤 Play를 멈췄다가 다시 시작한다
  - 보여야 할 것: Fill이 비어 있고 Percent가 "0%"다
  - 코드 준비: 화면 연결 필요
- [ ] Given `FeverManager`에 `FeverSpecSO`가 비어 있거나 기획 값이 잘못됐을 때, When Play를 시작하면, Then `FeverManager.Awake`에서 예외가 나고 Console에 이유가 나온다.
  - 할 일: FeverManager의 _spec을 비우거나 값을 0 등으로 바꾼 뒤 Play를 시작한다
  - 보여야 할 것: Console에 InvalidOperationException 또는 ArgumentException과 이유 메시지가 나온다
  - 코드 준비: 화면 연결 필요
- [ ] Given 1080×2400 세로 화면에서, Then 게이지가 HUD 안에서 잘리지 않고 `Percent`가 `LilitaOne SDF` 글꼴로 보인다.
  - 할 일: Game 뷰를 1080×2400으로 맞추고 HUD의 게이지와 Percent를 본다
  - 보여야 할 것: 게이지가 잘리지 않고 Percent가 LilitaOne SDF 글꼴이다
  - 코드 준비: 화면 연결 필요
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.
  - 할 일: Unity Console을 본다
  - 보여야 할 것: 컴파일 오류가 없다
  - 코드 준비: 됨
