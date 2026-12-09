# 이슈 3. 피버 시간 경과와 끝

- 기준 문서: `issues.md`(이슈 3), `prd.md`(ADR-4, ADR-6, ADR-7, ADR-9, ADR-10, 5장 용어), `spec-fixed.md`
- 상태: 시나리오 확정

## 시그니처

이슈 1·2의 시그니처(`issue-1.md`, `issue-2.md`)에 이 이슈가 더하거나 바꾸는 것만 적는다. 앞 이슈 Green이 테스트가 부르는 멤버만 채웠으므로 `FeverManager`(`Fever`, `DamageMultiplier`, `Awake`, `TryCharge`, 이벤트 발행), `UI_FeverGauge`(`Start`, `OnDestroy`, `Refresh`, `OnFeverStarted`), `FeverSpecSO.Spec`은 아직 `NotImplementedException` stub이고 `Capybara.Hit`에는 배율 곱하기와 충전이 없다. 그 stub을 채우는 일은 이 이슈의 시그니처 요구가 아니며, 아래 표는 이 이슈가 더하는 멤버와 바뀌는 동작만 적는다.

#### `Assets/02.Scripts/Outgame/Fever/4.Domain/Fever.cs` (고침)

`public class Fever : IReadOnlyFever`: 게임 시간을 받아 남은 피버 시간을 줄이고, 다 지나면 피버를 끄고 게이지를 비운다(ADR-7).

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 메서드 (더함) | `bool Tick(float deltaTime)`: ① `deltaTime`을 검사한다 → ② 피버가 아니면 아무것도 하지 않고 `false` → ③ `RemainingSeconds`에서 `deltaTime`을 뺀다 → ④ 0 이하가 되면 `IsActive`를 끄고 `ChargedClicks`와 `RemainingSeconds`를 0으로 만든 뒤 `true`, 아니면 `false` | `deltaTime`이 음수이거나 NaN이면(`!(deltaTime >= 0)`) 피버 여부와 상관없이 `ArgumentOutOfRangeException`을 던지고 상태는 그대로. 피버가 아니면 `false`이고 상태는 그대로. 0은 허용한다 |
| 프로퍼티 (바뀜) | `bool IsActive { get; }`: `Tick`으로 피버가 끝나면 `false` | — |
| 프로퍼티 (바뀜) | `int ChargedClicks { get; }`: `Tick`으로 피버가 끝나면 0. 그 뒤 `TryCharge`로 다시 1부터 찬다 | — |
| 프로퍼티 (바뀜) | `float RemainingSeconds { get; }`: 피버 중 `Tick`마다 `deltaTime`만큼 준다. 끝나면 0(음수로 남지 않음) | — |

`GaugeRatio`, `GaugePercent`, `DamageMultiplier`는 계산식이 그대로이며, 끝난 뒤에는 위 상태에 따라 0, 0, 1이 된다. `IReadOnlyFever`는 바꾸지 않는다(`Tick`은 상태를 바꾸므로 매니저만 부른다).

#### `Assets/02.Scripts/Outgame/Fever/3.Manager/FeverManager.cs` (고침)

`[DefaultExecutionOrder(-100)] public class FeverManager : SingletonBehaviour<FeverManager>`: 게임 시간을 흘려보내고 피버 끝을 알린다.

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 특성 (더함) | `[DefaultExecutionOrder(-100)]`: `Clicker`·`AutoClicker`(기본 순서 0)보다 먼저 `Update`해, 같은 프레임이면 시간이 먼저 흐른다(ADR-4). 완료 조건 검증(`ac-verifier`) 단계에서 코드로 확인한다 | — |
| Unity 메서드 (더함) | `private void Update()`: `Fever.Tick(Time.deltaTime)`이 `true`면 `OnFeverEnded`를 낸다. 앱 일시정지용 콜백은 두지 않는다(ADR-7) | `Tick`이 `false`면 알리지 않는다 |
| 이벤트 (더함) | `event Action OnFeverEnded`: `Tick`으로 피버가 끝난 프레임에 한 번 낸다 | — |

#### `Assets/02.Scripts/UI/Fever/UI_FeverGauge.cs` (고침)

`public class UI_FeverGauge : MonoBehaviour`: 피버 동안 `Fill`을 피버 시간에 걸쳐 1→0으로 줄이고, 피버 끝 알림에서 게이지를 비우고 퍼센트를 다시 보이며 배너를 끈다(ADR-9, ADR-10).

| 멤버 | 시그니처 | 실패하는 경우 |
| --- | --- | --- |
| 메서드 (바뀜) | `private void OnFeverStarted()`: 게이지 부분을 `_fill.DOKill()` → `_fill.fillAmount = 1` → `_fill.DOFillAmount(0f, FeverManager.Instance.Fever.DurationSeconds).SetEase(Ease.Linear)`로 한다. 게임 시간 기준(DOTween 기본값, `SetUpdate(true)`를 쓰지 않음). `Percent` 감추기와 배너 펀치는 이슈 2대로 | — |
| 메서드 (더함) | `private void OnFeverEnded()`: `_fill.DOKill()` → `_fill.fillAmount = 0` → `_percentText.gameObject.SetActive(true)` → `_percentText.text = "0%"` → `_banner.DOKill()` → `_banner.localScale = Vector3.one` → `_banner.gameObject.SetActive(false)`. 끝날 때는 연출하지 않는다 | — |
| 구독 (더함) | `Start`에서 `FeverManager.Instance.OnFeverEnded += OnFeverEnded`, `OnDestroy`에서 해제하고 `_fill.DOKill()`(배너 `DOKill`은 이슈 2대로) | `OnDestroy`에서 `FeverManager.Instance`가 null이면 해제하지 않는다(이슈 1과 같음). Tween 끊기는 그와 상관없이 한다 |

`Capybara.cs`는 이 이슈에서 바뀌지 않는다. 피버가 끝나면 `FeverManager.DamageMultiplier`가 1로 돌아오므로 그다음 타격부터 1배다.

#### 테스트 파일

| 파일 | 클래스 | 대상 | 새로 만듦 / 더함 |
| --- | --- | --- | --- |
| `Assets/02.Scripts/Tests/Editor/FeverTests.cs` | `FeverTests` | `Fever`(`Tick` 시간 경과·끝·인자 검사, 끝난 뒤 다시 채우기와 두 번째 피버) | 더함 |

`FeverManager`(`Update`, `OnFeverEnded` 발행, `[DefaultExecutionOrder]`), `UI_FeverGauge`(게이지 Tween, 끝 표시, 배너 끄기)는 MonoBehaviour라 EditMode 테스트 대상이 아니며, Play와 완료 조건 검증 단계에서 확인한다(ADR-6 Consequences).

#### 이슈 1·2 테스트와의 관계

- 피버 끝에서 `ChargedClicks`와 `RemainingSeconds`를 0으로 만드는 일은 `Tick` 안에서만 일어난다. 지금 `FeverTests`의 이슈 1·2 테스트는 `Tick`을 부르지 않으므로, 이 동작이 그 테스트의 상태를 바꾸지 않는다.
- 이슈 1의 "100번 채운 `Fever`에서 한 번 더 부르면 `false`, `ChargedClicks` 100 그대로"와 이슈 2의 "피버 중인 `Fever`에서 부르면 `false`, `ChargedClicks` 100, `RemainingSeconds` 15 그대로"는 `Tick`이 없으므로 이 이슈에서도 그대로 맞다.
- `TryCharge`, 생성자, 계산 프로퍼티의 식은 바꾸지 않는다. 그래서 이 이슈가 깨는 이슈 1·2 테스트는 없다.

## 테스트 시나리오

따로 적지 않으면 기획 값은 `FeverSpec(100, 15f, 2)`이다. "피버가 막 시작된 `Fever`"는 이 기획 값으로 100번 채운 `Fever`(`IsActive` true, `RemainingSeconds` 15)다. "피버가 끝난 `Fever`"는 피버가 막 시작된 `Fever`에 `Tick(15f)`를 부른 `Fever`다. `RemainingSeconds`의 소수 비교는 오차 0.0001 안에서 본다.

### 정상

- [x] [정상] `Fever.Tick` — 피버가 막 시작된 `Fever`에서 `Tick(1f)`를 부르면 `false`를 돌려주고 `IsActive` true, `RemainingSeconds` 14, `ChargedClicks` 100, `DamageMultiplier` 2다
- [x] [정상] `Fever.Tick` — 피버가 막 시작된 `Fever`에서 `Tick(7.5f)`를 두 번 부르면 첫 번째는 `false`(`IsActive` true, `RemainingSeconds` 7.5)이고 두 번째는 `true`(`IsActive` false, `RemainingSeconds` 0)다
- [x] [정상] `Fever.TryCharge` — 피버가 끝난 `Fever`에서 부르면 `true`를 돌려주고 `ChargedClicks` 1, `GaugePercent` 1, `IsActive` false, `DamageMultiplier` 1이다
- [x] [정상] `Fever.TryCharge` — 피버가 끝난 `Fever`에서 100번 부르면 100번 모두 `true`이고 마지막 충전 뒤 `IsActive` true, `RemainingSeconds` 15, `ChargedClicks` 100, `DamageMultiplier` 2다(두 번째 피버)

### 경계

- [x] [경계] `Fever.Tick` — 피버가 막 시작된 `Fever`에서 `Tick(14.9f)`를 부르면 `false`를 돌려주고 `IsActive` true, `RemainingSeconds`는 약 0.1(오차 0.0001), `DamageMultiplier` 2다
- [x] [경계] `Fever.Tick` — 피버가 막 시작된 `Fever`에서 `Tick(15f)`를 부르면 `true`를 돌려주고 `IsActive` false, `ChargedClicks` 0, `RemainingSeconds` 0, `GaugeRatio` 0, `GaugePercent` 0, `DamageMultiplier` 1이다
- [x] [경계] `Fever.Tick` — 피버가 막 시작된 `Fever`에서 `Tick(20f)`를 부르면 `true`를 돌려주고 `IsActive` false, `ChargedClicks` 0, `RemainingSeconds` 0(음수가 아님), `GaugeRatio` 0, `GaugePercent` 0, `DamageMultiplier` 1이다
- [x] [경계] `Fever.Tick` — 피버가 막 시작된 `Fever`에서 `Tick(0f)`를 부르면 예외 없이 `false`를 돌려주고 `IsActive` true, `RemainingSeconds` 15 그대로다
- [x] [경계] `Fever.Tick` — 피버가 끝난 `Fever`에서 `Tick(1f)`를 다시 부르면 `false`를 돌려주고 `IsActive` false, `ChargedClicks` 0, `RemainingSeconds` 0 그대로다(끝은 한 번만)
- [x] [경계] `Fever.Tick` — 99번 채운 `Fever`(피버 직전)에서 `Tick(20f)`를 부르면 `false`를 돌려주고 `ChargedClicks` 99, `GaugePercent` 99, `IsActive` false, `RemainingSeconds` 0 그대로다(피버가 아니면 게이지를 비우지 않음)
- [x] [경계] `Fever.Tick` — 필요 클릭 수 1, 피버 시간 0.01인 `FeverSpec(1, 0.01f, 2)`로 한 번 채운 `Fever`에서 `Tick(0.01f)`를 부르면 `true`를 돌려주고 `IsActive` false, `ChargedClicks` 0, `RemainingSeconds` 0이다

### 예외

- [x] [예외] `Fever.Tick` — 피버가 아닌 `Fever`(50번 채움)에서 `Tick(1f)`를 부르면 `false`를 돌려주고 `ChargedClicks` 50, `GaugePercent` 50, `IsActive` false, `RemainingSeconds` 0 그대로다
- [x] [예외] `Fever.Tick` — 새 `Fever`에서 `Tick(-1f)`를 부르면 `ArgumentOutOfRangeException`이 난다
- [x] [예외] `Fever.Tick` — 새 `Fever`에서 `Tick(float.NaN)`을 부르면 `ArgumentOutOfRangeException`이 난다
- [x] [예외] `Fever.Tick` — 피버가 막 시작된 `Fever`에서 `Tick(-1f)`와 `Tick(float.NaN)`을 부르면 각각 `ArgumentOutOfRangeException`이 나고, 그 뒤 `IsActive` true, `RemainingSeconds` 15, `ChargedClicks` 100 그대로다

### 완료 조건 대조

| EditMode 완료 조건 | 맡는 시나리오 |
| --- | --- |
| Given 피버가 아닌 `Fever`, When `Tick(1f)`를 부르면, Then `false`이고 상태는 그대로다. | [예외] `Fever.Tick` — 피버가 아닌 `Fever`(50번 채움)에서 `Tick(1f)` … |
| Given 피버가 막 시작된 `Fever`, When `Tick(14.9f)`를 부르면, Then `false`이고 `IsActive` true, `RemainingSeconds`는 약 0.1이다. | [경계] `Fever.Tick` — 피버가 막 시작된 `Fever`에서 `Tick(14.9f)` … |
| Given 피버가 막 시작된 `Fever`, When `Tick(15f)`를 부르면, Then `true`이고 `IsActive` false, `ChargedClicks` 0, `RemainingSeconds` 0, `GaugePercent` 0, `DamageMultiplier` 1이다. | [경계] `Fever.Tick` — 피버가 막 시작된 `Fever`에서 `Tick(15f)` … |
| Given 피버가 막 시작된 `Fever`, When `Tick(20f)`를 부르면, Then `true`이고 위와 같은 상태다. | [경계] `Fever.Tick` — 피버가 막 시작된 `Fever`에서 `Tick(20f)` … |
| Given 피버가 막 시작된 `Fever`, When `Tick(7.5f)`를 두 번 부르면, Then 첫 번째는 `false`, 두 번째는 `true`다. | [정상] `Fever.Tick` — 피버가 막 시작된 `Fever`에서 `Tick(7.5f)`를 두 번 … |
| Given 피버가 막 끝난 `Fever`, When `Tick(1f)`를 다시 부르면, Then `false`다(끝은 한 번만). | [경계] `Fever.Tick` — 피버가 끝난 `Fever`에서 `Tick(1f)`를 다시 … |
| Given 피버가 끝난 `Fever`, When `TryCharge`를 부르면, Then `true`이고 `ChargedClicks` 1이다. | [정상] `Fever.TryCharge` — 피버가 끝난 `Fever`에서 부르면 … |
| Given `Fever`, When `Tick(-1f)` 또는 `Tick(float.NaN)`을 부르면, Then `ArgumentOutOfRangeException`이 난다. | [예외] `Fever.Tick` — 새 `Fever`에서 `Tick(-1f)` …, [예외] `Fever.Tick` — 새 `Fever`에서 `Tick(float.NaN)` … |
| (시그니처에서 나옴) | [정상] `Tick(1f)`로 14초 남음, [정상] 끝난 뒤 100번 채워 두 번째 피버, [경계] `Tick(0f)` 허용, [경계] 99번 채운 `Fever`에서 `Tick(20f)`, [경계] 필요 클릭 수 1·피버 시간 0.01, [예외] 피버 중 잘못된 인자 뒤 상태 그대로 |

## Play로 확인

- [ ] Given 피버가 시작됐을 때, Then `Fill`이 15초에 걸쳐 고르게 줄어들고, 그동안 `Percent`는 감춰져 있고 `Banner`는 켜져 있다.
- [ ] Given 피버 시작 뒤 15초가 지났을 때, Then `Fill`은 0, `Percent`는 "0%"로 다시 보이고, `Banner`는 꺼진다.
- [ ] Given 피버가 끝난 뒤, When 카피바라를 수동으로 누르면, Then 대미지·골드는 1배이고 게이지가 1%가 된다. 오리 공격도 1배다.
- [ ] Given 피버 중일 때, When 에디터의 Pause로 몇 초 멈췄다가 다시 진행하면, Then 멈춘 동안 게이지가 줄지 않고, 피버는 멈춘 시간을 빼고 15초 뒤에 끝난다.
- [ ] Given 피버가 두 번째로 시작됐을 때, Then 배너 펀치와 게이지 줄어듦이 첫 번째와 같게 다시 재생되고, 배너가 커진 채로 남지 않는다.
- [ ] Given 피버 중일 때, When Play를 멈췄다 다시 시작하면, Then 피버는 꺼져 있고 게이지는 0%다.
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

## 자율 루프 결과

### 이슈 3. 피버 시간 경과와 끝

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 시나리오 15개, 이미 동작 0개 |
| Red | OK | 실패 15개(구현 없음 15, 동작 없음 0) |
| Green | OK | 1번째 시도에 통과, 전체 225개 통과 |
| 검증 | OK | EditMode 완료 조건 8/8 충족. `FeverManager`에 `[DefaultExecutionOrder(-100)]` 선언 있음(단, `Update`가 아직 stub이라 효과는 화면 연결 뒤) |
| Refactor | OK | 고친 것 0개, 테스트 225개 유지 |

#### Play로 확인 (사람이 볼 것)

`FeverManager`(`Fever`, `DamageMultiplier`, `Awake`, `Update`, `TryCharge`, 이벤트 발행), `UI_FeverGauge`(`Start`, `OnDestroy`, `Refresh`, `OnFeverStarted`, `OnFeverEnded`), `FeverSpecSO.Spec`은 아직 stub이고, `Capybara.Hit`에는 배율 곱하기와 수동 클릭 충전이 아직 없다. 아래 항목은 이 코드와 씬 연결을 마친 뒤 본다.

- [ ] Given 피버가 시작됐을 때, Then `Fill`이 15초에 걸쳐 고르게 줄어들고, 그동안 `Percent`는 감춰져 있고 `Banner`는 켜져 있다.
  - 할 일: 게이지를 100%까지 채워 피버를 켜고 15초 동안 본다
  - 보여야 할 것: Fill이 1에서 0으로 일정하게 줄고, Percent는 숨겨지고, Banner는 켜져 있다
  - 코드 준비: 화면 연결 필요
- [ ] Given 피버 시작 뒤 15초가 지났을 때, Then `Fill`은 0, `Percent`는 "0%"로 다시 보이고, `Banner`는 꺼진다.
  - 할 일: 피버를 시작하고 15초를 기다린다
  - 보여야 할 것: Fill 0, Percent "0%", Banner 꺼짐
  - 코드 준비: 화면 연결 필요
- [ ] Given 피버가 끝난 뒤, When 카피바라를 수동으로 누르면, Then 대미지·골드는 1배이고 게이지가 1%가 된다. 오리 공격도 1배다.
  - 할 일: 피버가 끝난 뒤 카피바라를 누르고 오리 공격도 본다
  - 보여야 할 것: 플로터와 골드가 1배이고 Percent가 "1%"다
  - 코드 준비: 화면 연결 필요
- [ ] Given 피버 중일 때, When 에디터의 Pause로 몇 초 멈췄다가 다시 진행하면, Then 멈춘 동안 게이지가 줄지 않고, 피버는 멈춘 시간을 빼고 15초 뒤에 끝난다.
  - 할 일: 피버 중에 에디터 Pause를 몇 초 눌렀다 해제한다
  - 보여야 할 것: Pause 동안 Fill이 멈추고, 멈춘 시간을 뺀 15초 뒤에 피버가 끝난다
  - 코드 준비: 화면 연결 필요
- [ ] Given 피버가 두 번째로 시작됐을 때, Then 배너 펀치와 게이지 줄어듦이 첫 번째와 같게 다시 재생되고, 배너가 커진 채로 남지 않는다.
  - 할 일: 피버를 한 번 끝내고 다시 채워 두 번째 피버를 시작한다
  - 보여야 할 것: 펀치와 Fill 감소가 첫 번째와 같고 배너가 스케일 1로 돌아온다
  - 코드 준비: 화면 연결 필요
- [ ] Given 피버 중일 때, When Play를 멈췄다 다시 시작하면, Then 피버는 꺼져 있고 게이지는 0%다.
  - 할 일: 피버 중에 Play를 멈췄다 다시 시작한다
  - 보여야 할 것: 피버 꺼짐, 게이지 0%, Banner 꺼짐
  - 코드 준비: 화면 연결 필요
- [ ] Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.
  - 할 일: Unity Console을 본다
  - 보여야 할 것: 컴파일 오류가 없다(Green·Refactor 단계에서 컴파일과 테스트 225개 통과 확인)
  - 코드 준비: 됨
