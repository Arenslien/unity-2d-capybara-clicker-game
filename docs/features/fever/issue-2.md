# 이슈 2. 피버 시작: 배너와 대미지 2배

- 기준 문서: `issues.md`(이슈 2), `prd.md`(ADR-6, ADR-10, 5장 용어), `spec-fixed.md`
- 상태: 시나리오 확정

## 시그니처

이슈 1의 시그니처(`issue-1.md`)에 이 이슈가 더하거나 바꾸는 것만 적는다. 이슈 1 Green이 테스트가 부르는 멤버만 채웠으므로 `FeverManager`(`Fever`, `Awake`, `TryCharge`), `UI_FeverGauge`(`Start`, `OnDestroy`, `Refresh`), `FeverSpecSO.Spec`은 아직 `NotImplementedException` stub이고 `Capybara.Hit`에는 충전 단계(ADR-6 ④)가 없다. 그 stub을 채우는 일은 이 이슈의 시그니처 요구가 아니며, 아래 표는 이 이슈가 더하는 멤버와 바뀌는 동작만 적는다.

#### `Assets/02.Scripts/Outgame/Fever/4.Domain/IReadOnlyFever.cs` (고침)

`public interface IReadOnlyFever`: 피버 상태를 읽기만 하는 약속. 남은 시간과 피버 시간을 더한다.

| 멤버 | 시그니처 |
| --- | --- |
| 프로퍼티 (더함) | `float RemainingSeconds { get; }` |
| 프로퍼티 (더함) | `float DurationSeconds { get; }` |

#### `Assets/02.Scripts/Outgame/Fever/4.Domain/Fever.cs` (고침)

`public class Fever : IReadOnlyFever`: 게이지가 가득 차는 충전에서 피버를 켜고, 피버 중에는 기획 배율을 돌려준다. 피버를 끄는 일(`Tick`)은 이슈 3이다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 생성자 | `Fever(FeverSpec spec)`: 시그니처와 검사는 그대로. 꺼짐, `RemainingSeconds` 0으로 시작 | 이슈 1과 같다 |
| 메서드 (바뀜) | `bool TryCharge()`: 클릭 하나를 채운 뒤 `ChargedClicks`가 `RequiredClicks`에 닿으면 `IsActive`를 켜고 `RemainingSeconds`를 `DurationSeconds`로 채운다 | 피버 중(`IsActive`)이면 `false`를 돌려주고 `ChargedClicks`, `RemainingSeconds`, `IsActive`는 그대로. 이 이슈에서는 가득 참과 피버 중이 같은 상태이므로 이슈 1의 "가득 찼으면 `false`"와 어긋나지 않는다 |
| 프로퍼티 (바뀜) | `bool IsActive { get; }`: 피버 중이면 `true` | — |
| 프로퍼티 (바뀜) | `double DamageMultiplier { get; }`: 피버 중이면 `spec.DamageMultiplier`, 아니면 1 | — |
| 프로퍼티 (더함) | `float RemainingSeconds { get; }`: 꺼져 있으면 0, 피버가 켜지는 충전에서 `DurationSeconds` | — |
| 프로퍼티 (더함) | `float DurationSeconds { get; }`: `spec.DurationSeconds` | — |

#### `Assets/02.Scripts/Outgame/Fever/3.Manager/FeverManager.cs` (고침)

`public class FeverManager : SingletonBehaviour<FeverManager>`: 지금 대미지 배율을 내놓고 피버 시작을 알린다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 프로퍼티 (더함) | `double DamageMultiplier { get; }`: `Fever.DamageMultiplier` | — |
| 이벤트 (더함) | `event Action OnFeverStarted`: 충전으로 피버가 켜지면 낸다. 같은 충전에서 `OnFeverGaugeChanged` 다음에 낸다 | 피버를 켜지 않은 충전이나 실패한 충전(`false`)에서는 내지 않는다 |

#### `Assets/02.Scripts/Ingame/Capybara/Capybara.cs` (고침)

`Hit(double damage, Vector2 hitPosition, ClickType clickType)` 시그니처는 그대로다.

- 맨 앞에 `damage × FeverManager.Instance.DamageMultiplier`로 최종 대미지를 만드는 단계를 더하고(ADR-6 ①단계), 골드 더하기(②)와 `ClickInfo`(③)에 그 최종 대미지를 쓴다. `ClickType`과 상관없이 곱한다(ADR-2).
- 충전(④)은 이슈 1 시그니처대로 맨 끝 자리이므로, 피버를 켜는 100번째 클릭은 1배다.

#### `Assets/02.Scripts/UI/Fever/UI_FeverGauge.cs` (고침)

`public class UI_FeverGauge : MonoBehaviour`: 피버 시작 알림을 받아 게이지를 채우고 퍼센트를 감추며 배너를 펀치와 함께 켠다(ADR-9 시작 부분 중 `Fill` 1, ADR-10). `Fill` 줄이기 Tween과 끝 처리는 이슈 3이다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 인스펙터 필드 (더함) | `[Header("배너 펀치 (DOPunchScale)")] [SerializeField] private float _bannerPunchScale = 0.2f`, `[SerializeField] private float _bannerPunchDuration = 0.15f`, `[SerializeField] private int _bannerPunchVibrato = 5`, `[SerializeField] private float _bannerPunchElasticity = 0.5f` (시작 값은 `ScaleFeedback`과 같다) | — |
| 메서드 (더함) | `private void OnFeverStarted()`: `_fill.fillAmount = 1` → `_percentText.gameObject.SetActive(false)` → `_banner.gameObject.SetActive(true)` → `_banner.DOKill()` → `_banner.localScale = Vector3.one` → `_banner.DOPunchScale(Vector3.one * _bannerPunchScale, _bannerPunchDuration, _bannerPunchVibrato, _bannerPunchElasticity)` | — |
| 구독 (더함) | `Start`에서 `FeverManager.Instance.OnFeverStarted += OnFeverStarted`, `OnDestroy`에서 해제하고 `_banner.DOKill()` | `OnDestroy`에서 `FeverManager.Instance`가 null이면 해제하지 않는다(이슈 1과 같음) |

#### 테스트 파일

| 파일 | 클래스 | 대상 | 새로 만듦 / 더함 |
| --- | --- | --- | --- |
| `Assets/02.Scripts/Tests/Editor/FeverTests.cs` | `FeverTests` | `Fever`(피버 시작, 피버 중 충전 무시, 배율, `RemainingSeconds`, `DurationSeconds`) | 더함 |

`FeverManager`(이벤트 순서), `Capybara.Hit`(배율 적용 순서), `UI_FeverGauge`(배너·펀치·게이지 표시)는 MonoBehaviour라 EditMode 테스트 대상이 아니며 Play로 확인한다(ADR-6 Consequences).

#### 이슈 1 테스트와의 관계

- 이슈 1의 "100번 채운 `Fever`에서 한 번 더 부르면 `false`, `ChargedClicks` 100, `GaugeRatio` 1, `GaugePercent` 100 그대로"는 이 이슈에서도 맞다. 100번째 충전에서 피버가 켜지고, 피버 중 `TryCharge`는 `false`이며 클릭 수를 바꾸지 않기 때문이다.
- 이슈 1의 "필요 클릭 수 1, 한 번 채운 뒤 다음 `TryCharge`는 `false`"도 피버 중 충전 무시로 그대로 맞다.
- 이슈 1 테스트 가운데 가득 찬 뒤의 `IsActive`나 `DamageMultiplier`를 확인하는 것은 없다(`IsActive` false, `DamageMultiplier` 1은 0번·3번 채운 `Fever`에서만 확인한다). 그래서 이 이슈가 깨는 이슈 1 테스트는 없다.

## 테스트 시나리오

따로 적지 않으면 기획 값은 `FeverSpec(100, 15f, 2)`이다. "피버 중인 `Fever`"는 이 기획 값으로 100번 채운 `Fever`다.

### 정상

- [x] [정상] `Fever.TryCharge` — 99번 채운 `Fever`에서 한 번 더 부르면 `true`를 돌려주고 `IsActive` true, `RemainingSeconds` 15, `ChargedClicks` 100, `GaugeRatio` 1, `GaugePercent` 100이다
- [x] [정상] `Fever.DamageMultiplier` — 99번 채운 `Fever`에서 `TryCharge` 전에 읽으면 1이고, `TryCharge`를 부른 뒤 다시 읽으면 2다
- [x] [정상] `Fever.DamageMultiplier` — 배율이 3인 기획 값 `FeverSpec(100, 15f, 3)`으로 100번 채워 피버를 켜면 3이다
- [x] [정상] `Fever 생성자` — 기획 값(100 / 15 / 2)으로 만들면 `RemainingSeconds` 0, `DurationSeconds` 15다
- [x] [정상] `IReadOnlyFever` — 피버 중인 `Fever`를 `IReadOnlyFever`로 읽으면 `IsActive` true, `RemainingSeconds` 15, `DurationSeconds` 15, `DamageMultiplier` 2, `ChargedClicks` 100이다
- [x] [정상] `Fever.DamageMultiplier` — 피버가 아닌 `Fever`(새 `Fever`, 3번 채운 `Fever`)는 1이다 (기존 테스트: FeverTests.기획_값100_15_2으로_만들면_ChargedClicks_0_RequiredClicks_100_GaugeRatio_0_GaugePercent_0_IsActive_false_DamageMultiplier_1이다, FeverTests.IReadOnlyFever_3번_채운_Fever를_IReadOnlyFever로_읽으면_ChargedClicks_3_RequiredClicks_100_GaugeRatio_0점03_GaugePercent_3_IsActive_false_DamageMultiplier_1이다)

### 경계

- [x] [경계] `Fever.TryCharge` — 98번 채운 `Fever`에서 한 번 더 부르면(99번째) `true`를 돌려주고 `IsActive` false, `RemainingSeconds` 0, `DamageMultiplier` 1, `GaugePercent` 99다
- [x] [경계] `Fever.TryCharge` — 필요 클릭 수가 최솟값 1인 `FeverSpec(1, 15f, 2)`에서 한 번 부르면 `true`를 돌려주고 `IsActive` true, `RemainingSeconds` 15, `DamageMultiplier` 2다
- [x] [경계] `Fever.TryCharge` — 피버 시간 0.01, 배율 1.01인 `FeverSpec(100, 0.01f, 1.01)`로 100번 채우면 `IsActive` true, `RemainingSeconds` 0.01, `DurationSeconds` 0.01, `DamageMultiplier` 1.01이다

### 예외

- [x] [예외] `Fever.TryCharge` — 피버 중인 `Fever`에서 부르면 `false`를 돌려주고 `ChargedClicks` 100, `RemainingSeconds` 15, `IsActive` true, `DamageMultiplier` 2 그대로다
- [x] [예외] `Fever.TryCharge` — 피버 중인 `Fever`에서 10번 더 부르면 10번 모두 `false`이고 `ChargedClicks` 100, `GaugePercent` 100, `RemainingSeconds` 15 그대로다

### 완료 조건 대조

| EditMode 완료 조건 | 맡는 시나리오 |
| --- | --- |
| Given 99번 채운 `Fever`, When `TryCharge`를 부르면, Then `IsActive` true, `RemainingSeconds` 15, `ChargedClicks` 100, `GaugeRatio` 1이다. | [정상] `Fever.TryCharge` — 99번 채운 `Fever`에서 한 번 더 부르면 … |
| Given 99번 채운 `Fever`, When `DamageMultiplier`를 읽은 뒤 `TryCharge`를 부르고 다시 읽으면, Then 처음 값은 1이고 나중 값은 2다. | [정상] `Fever.DamageMultiplier` — 99번 채운 `Fever`에서 `TryCharge` 전에 읽으면 1 … |
| Given 피버 중인 `Fever`, When `TryCharge`를 부르면, Then `false`를 돌려주고 `ChargedClicks`와 `RemainingSeconds`는 그대로다. | [예외] `Fever.TryCharge` — 피버 중인 `Fever`에서 부르면 … |
| Given 배율이 3인 기획 값으로 피버를 켠 `Fever`, Then `DamageMultiplier`는 3이다. | [정상] `Fever.DamageMultiplier` — 배율이 3인 기획 값 … |
| Given 피버가 아닌 `Fever`, Then `DamageMultiplier`는 1이다(이슈 1 테스트로 충족). | [정상] `Fever.DamageMultiplier` — 피버가 아닌 `Fever` … (기존 테스트) |
| (시그니처에서 나옴) | [정상] `Fever 생성자` `RemainingSeconds` 0·`DurationSeconds` 15, [정상] `IReadOnlyFever`로 읽기, [경계] 99번째 충전은 꺼짐, [경계] 필요 클릭 수 1, [경계] 0.01초·배율 1.01, [예외] 피버 중 10번 충전 |

## Play로 확인

- [ ] Given 게이지가 99%일 때, When 카피바라를 수동으로 한 번 더 누르면, Then 그 클릭의 대미지 플로터와 늘어난 골드는 클릭 파워 그대로(1배)이고, `Banner`가 스케일 펀치와 함께 켜지며, `Fill`은 가득 차고 `Percent`는 감춰진다.
- [ ] Given 피버 중일 때, When 카피바라를 수동으로 누르면, Then 플로터 숫자와 늘어난 골드가 클릭 파워의 2배이고, 게이지는 바뀌지 않는다.
- [ ] Given 피버 중일 때, When 오리 자동 공격이 때리면, Then 플로터 숫자와 늘어난 골드가 자동 파워의 2배다.
- [ ] Given 피버 중일 때, When 클릭 파워 업그레이드를 사고 카피바라를 누르면, Then 오른 클릭 파워의 2배가 들어간다.
- [ ] Given 1080×2400 세로 화면에서, Then 「FEVER MODE」 배너가 펀치 동안에도 화면 밖으로 잘리지 않는다.
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

## 자율 루프 결과

### 이슈 2. 피버 시작: 배너와 대미지 2배

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 시나리오 11개(기존 테스트로 충족 1개), 이미 동작 0개 |
| Red | OK | 새 테스트 10개 실패(구현 없음 4, 동작 없음 6) |
| Green | OK | 1번째 시도에 통과, 전체 210개 통과 |
| 검증 | OK | EditMode 완료 조건 5/5 충족 |
| Refactor | OK | 주석 2개 고침(`Fever` 클래스 주석, `IReadOnlyFever` 주석), 테스트 210개 유지 |

#### Play로 확인 (사람이 볼 것)

`FeverManager`(`Fever`, `DamageMultiplier`, `Awake`, `TryCharge`, `OnFeverStarted` 발행), `UI_FeverGauge`(`Start`, `OnDestroy`, `Refresh`, 피버 시작 처리와 배너 펀치), `FeverSpecSO.Spec`은 아직 stub이고, `Capybara.Hit`에는 배율 곱하기와 수동 클릭 충전이 아직 없다. 아래 항목은 이 코드와 씬 연결을 마친 뒤 본다.

- [ ] Given 게이지가 99%일 때, When 카피바라를 수동으로 한 번 더 누르면, Then 그 클릭의 대미지 플로터와 늘어난 골드는 클릭 파워 그대로(1배)이고, `Banner`가 스케일 펀치와 함께 켜지며, `Fill`은 가득 차고 `Percent`는 감춰진다.
  - 할 일: 카피바라를 99번 누른 뒤(또는 FeverSpec.asset의 필요 클릭을 5로 줄여 4번 누른 뒤) 한 번 더 누른다
  - 보여야 할 것: 마지막 클릭은 1배, FEVER MODE 배너가 펀치와 함께 나타나고, Fill이 가득 차고 Percent가 사라진다
  - 코드 준비: 화면 연결 필요
- [ ] Given 피버 중일 때, When 카피바라를 수동으로 누르면, Then 플로터 숫자와 늘어난 골드가 클릭 파워의 2배이고, 게이지는 바뀌지 않는다.
  - 할 일: 피버가 켜진 뒤 카피바라를 누른다
  - 보여야 할 것: 플로터와 골드 증가가 클릭 파워의 2배이고 Fill은 그대로다
  - 코드 준비: 화면 연결 필요
- [ ] Given 피버 중일 때, When 오리 자동 공격이 때리면, Then 플로터 숫자와 늘어난 골드가 자동 파워의 2배다.
  - 할 일: 피버가 켜진 뒤 오리 공격을 지켜본다
  - 보여야 할 것: 오리 타격의 플로터와 골드 증가가 자동 파워의 2배다
  - 코드 준비: 화면 연결 필요
- [ ] Given 피버 중일 때, When 클릭 파워 업그레이드를 사고 카피바라를 누르면, Then 오른 클릭 파워의 2배가 들어간다.
  - 할 일: 피버 중에 클릭 파워 업그레이드를 사고 카피바라를 누른다
  - 보여야 할 것: 새 클릭 파워의 2배가 들어간다
  - 코드 준비: 화면 연결 필요
- [ ] Given 1080×2400 세로 화면에서, Then 「FEVER MODE」 배너가 펀치 동안에도 화면 밖으로 잘리지 않는다.
  - 할 일: Game 뷰를 1080×2400으로 맞추고 피버를 시작해 배너 펀치를 본다
  - 보여야 할 것: 펀치 중에도 배너가 잘리지 않는다
  - 코드 준비: 화면 연결 필요
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.
  - 할 일: Unity Console을 본다
  - 보여야 할 것: 컴파일 오류가 없다(Green·Refactor 단계에서 컴파일과 테스트 210개 통과 확인)
  - 코드 준비: 됨
