# 피버 모드 이슈 분해

- 기준 문서: `prd.md`(구조는 ADR-6), `spec-fixed.md`
- 원칙: 수직 슬라이싱. 이슈 하나만 끝내도 화면에서 보여 줄 수 있는 동작이 있고, 뒤 이슈는 앞 이슈의 결과를 쓴다.
- 완료 조건은 Given-When-Then 형식이다. EditMode 테스트로 확인할 수 없는 것은 「Play로 확인」에 따로 적는다.
- 이미 커밋된 것: `UI_FeverGauge` 프리팹과 그 스프라이트(`Assets/03_Sprite/UI/`), `GameScene`의 `--- UI ---/HUD/UI_FeverGauge` 배치(`bae4b48`). 피버 코드는 없다. 고칠 기존 코드는 `Capybara.cs` 하나다(ADR-6).
- 커밋 전인 것: `CLAUDE.md` 범위 수정(피버 모드를 "만드는 것"으로 옮김).
- 확인 팁: Play로 확인할 때 `FeverSpec.asset` 값을 잠시 줄여도 된다(예: 필요 클릭 5, 피버 시간 3초). 확인이 끝나면 100 / 15 / 2로 되돌린다.

| 순서 | 이슈 | 화면에서 보여 줄 동작 | 관련 사용자 스토리 |
| --- | --- | --- | --- |
| 1 | 수동 클릭으로 피버 게이지 채우기 | 카피바라를 누를 때마다 게이지와 퍼센트가 1%씩 오르고, 오리 공격으로는 오르지 않는다 | US-1, US-7 |
| 2 | 피버 시작: 배너와 대미지 2배 | 100번째 클릭에서 배너가 튀어나오며 켜지고, 그 뒤 수동·오리 타격의 플로터와 골드가 2배가 된다 | US-2, US-3 |
| 3 | 피버 시간 경과와 끝 | 피버 동안 게이지가 15초에 걸쳐 줄어들고, 끝나면 배너가 꺼지고 0%부터 다시 채운다 | US-4, US-5, US-6 |

---

## 이슈 1. 수동 클릭으로 피버 게이지 채우기

### 설명

카피바라를 수동 클릭할 때마다 피버 게이지가 한 칸씩 차고, `UI_FeverGauge`의 `Fill`과 `Percent`에 보인다. 이 이슈에서는 게이지가 가득 차도 피버가 시작되지 않고 100%에서 멈춘다(피버 시작은 이슈 2).

- 기획 값 `FeverSpec`, `FeverSpecSO`(`Outgame/Fever/4.Domain/`)와 에셋 `Assets/08.Data/FeverSpec.asset`(100 / 15 / 2)을 만든다(ADR-3).
- 엔티티 `Fever`와 `IReadOnlyFever`(`4.Domain`)를 만든다. 이 이슈에서는 생성자의 기획 값 검사, `TryCharge()`(가득 찼으면 `false`), `ChargedClicks`, `RequiredClicks`, `GaugeRatio`, `GaugePercent`, `IsActive`(항상 `false`), `DamageMultiplier`(항상 1)까지만 한다.
- `FeverManager`(`3.Manager`)를 만든다. `Awake`에서 `FeverSpecSO`를 확인하고 `new Fever(spec)`을 만든다. `IReadOnlyFever Fever`, `bool TryCharge()`, `event Action OnFeverGaugeChanged`를 내놓는다. 저장소와 계정 확인은 두지 않는다(ADR-8).
- `Capybara.Hit`의 맨 끝에서 `ClickType.Manual`이면 `FeverManager.Instance.TryCharge()`를 부른다(ADR-6 ④단계).
- `UI_FeverGauge`(`Assets/02.Scripts/UI/Fever/`)를 만든다. `OnFeverGaugeChanged`를 구독해 `Fill`과 `Percent`를 갱신한다(ADR-9 중 충전 부분).
- `GameScene`의 `--- Manager ---` 아래에 `FeverManager`를 두고 `FeverSpec.asset`을 연결한다. 이미 배치된 `--- UI ---/HUD/UI_FeverGauge` 인스턴스에 `UI_FeverGauge`를 붙이고 `Fill`·`Percent`·`Banner`를 연결한다. 프리팹 원본은 고치지 않는다.

선행 결정:

- 프리팹·씬 배치는 이 이슈보다 먼저 따로 커밋하기로 정했다(`bae4b48`).
- ADR-1·5의 TODO는 근거 정리이고 결정 내용은 `spec-fixed.md`에 있으므로, 이 이슈를 막지 않는다.

### 완료 조건

EditMode 테스트

- Given 기획 값(100 / 15 / 2)으로 만든 `Fever`, When 아무것도 하지 않으면, Then `ChargedClicks` 0, `GaugeRatio` 0, `GaugePercent` 0, `IsActive` false, `DamageMultiplier` 1이다.
- Given 새 `Fever`, When `TryCharge`를 한 번 부르면, Then `true`를 돌려주고 `ChargedClicks` 1, `GaugeRatio` 0.01, `GaugePercent` 1이다.
- Given 99번 채운 `Fever`, When `TryCharge`를 부르면, Then `true`를 돌려주고 `ChargedClicks` 100, `GaugeRatio` 1, `GaugePercent` 100이다.
- Given 100번 채운 `Fever`, When `TryCharge`를 부르면, Then `false`를 돌려주고 `ChargedClicks`는 100 그대로다.
- Given 필요 클릭 수가 3인 기획 값, When 한 번 채우면, Then `GaugePercent`는 33(내림)이다.
- Given 기획 값이 null일 때, When `Fever`를 만들면, Then `ArgumentNullException`이 난다.
- Given 필요 클릭 수가 0 또는 -1, 피버 시간이 0 또는 NaN, 배율이 1 또는 NaN인 기획 값, When `Fever`를 만들면, Then 각각 `ArgumentException`이 난다.

Play로 확인

- Given 로그인해 `GameScene`에 들어왔을 때, Then `Fill`은 비어 있고 `Percent`는 "0%", `Banner`는 꺼져 있다.
- Given 게이지가 0%일 때, When 카피바라를 수동으로 N번 누르면, Then `Fill`이 N/100만큼 차고 `Percent`가 "N%"가 된다.
- Given 게이지가 N%일 때, When 오리 자동 공격이 카피바라를 때리면, Then 게이지와 `Percent`는 바뀌지 않는다.
- Given 게이지가 N%일 때, When 카피바라 밖을 누르면, Then 게이지는 바뀌지 않는다.
- Given 100%까지 채웠을 때, When 더 누르면, Then 게이지는 100%에 머문다(피버 시작은 이슈 2).
- Given 게이지를 채운 뒤, When Play를 멈추고 다시 시작하면, Then 게이지는 0%부터 시작한다(저장하지 않음).
- Given `FeverManager`에 `FeverSpecSO`가 비어 있거나 기획 값이 잘못됐을 때, When Play를 시작하면, Then `FeverManager.Awake`에서 예외가 나고 Console에 이유가 나온다.
- Given 1080×2400 세로 화면에서, Then 게이지가 HUD 안에서 잘리지 않고 `Percent`가 `LilitaOne SDF` 글꼴로 보인다.
- Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

---

## 이슈 2. 피버 시작: 배너와 대미지 2배

### 설명

게이지를 가득 채우는 순간 피버가 시작되어 배너가 튀어나오며 켜지고, 그다음 타격부터 수동·오리 모두 대미지가 2배가 된다. 이슈 1의 `Fever`, `FeverManager`, `UI_FeverGauge`, `Capybara.Hit` 충전을 쓴다. 이 이슈에서는 피버가 끝나지 않는다(끝은 이슈 3).

- `Fever.TryCharge`가 `RequiredClicks`에 닿으면 `IsActive`를 켜고 `RemainingSeconds`를 `DurationSeconds`로 채운다. `DamageMultiplier`는 피버 중이면 기획 배율을 돌려준다. `RemainingSeconds`, `DurationSeconds`를 `IReadOnlyFever`에 더한다.
- `FeverManager`에 `double DamageMultiplier`와 `event Action OnFeverStarted`를 더한다. 피버를 켠 충전에서는 `OnFeverGaugeChanged` 다음에 `OnFeverStarted`를 낸다.
- `Capybara.Hit`의 맨 앞에서 `damage × FeverManager.Instance.DamageMultiplier`로 최종 대미지를 만들고, 골드와 `ClickInfo`에 그 값을 쓴다. 충전은 이슈 1대로 맨 끝에 있으므로, 100번째 클릭은 1배다(ADR-6 ①~④단계).
- `UI_FeverGauge`가 `OnFeverStarted`를 구독해 `Fill`을 1로, `Percent`를 감추고, `Banner`를 켜며 스케일 펀치를 재생한다(ADR-10). 펀치 값 네 개는 `[SerializeField]`로 두고 시작 값은 `ScaleFeedback`과 같게 한다.

### 완료 조건

EditMode 테스트

- Given 99번 채운 `Fever`, When `TryCharge`를 부르면, Then `IsActive` true, `RemainingSeconds` 15, `ChargedClicks` 100, `GaugeRatio` 1이다.
- Given 99번 채운 `Fever`, When `DamageMultiplier`를 읽은 뒤 `TryCharge`를 부르고 다시 읽으면, Then 처음 값은 1이고 나중 값은 2다.
- Given 피버 중인 `Fever`, When `TryCharge`를 부르면, Then `false`를 돌려주고 `ChargedClicks`와 `RemainingSeconds`는 그대로다.
- Given 배율이 3인 기획 값으로 피버를 켠 `Fever`, Then `DamageMultiplier`는 3이다.
- Given 피버가 아닌 `Fever`, Then `DamageMultiplier`는 1이다(이슈 1 테스트로 충족).

Play로 확인

- Given 게이지가 99%일 때, When 카피바라를 수동으로 한 번 더 누르면, Then 그 클릭의 대미지 플로터와 늘어난 골드는 클릭 파워 그대로(1배)이고, `Banner`가 스케일 펀치와 함께 켜지며, `Fill`은 가득 차고 `Percent`는 감춰진다.
- Given 피버 중일 때, When 카피바라를 수동으로 누르면, Then 플로터 숫자와 늘어난 골드가 클릭 파워의 2배이고, 게이지는 바뀌지 않는다.
- Given 피버 중일 때, When 오리 자동 공격이 때리면, Then 플로터 숫자와 늘어난 골드가 자동 파워의 2배다.
- Given 피버 중일 때, When 클릭 파워 업그레이드를 사고 카피바라를 누르면, Then 오른 클릭 파워의 2배가 들어간다.
- Given 1080×2400 세로 화면에서, Then 「FEVER MODE」 배너가 펀치 동안에도 화면 밖으로 잘리지 않는다.
- Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

---

## 이슈 3. 피버 시간 경과와 끝

### 설명

피버가 게임 시간으로 15초 동안 이어지고, 그동안 게이지가 남은 시간만큼 줄어든다. 15초가 지나면 피버가 끝나 대미지가 1배로 돌아오고, 게이지가 비고 배너가 꺼지며, 다시 0%부터 채울 수 있다. 이슈 2의 피버 시작과 `OnFeverStarted`를 쓴다.

- `Fever.Tick(float deltaTime)`을 만든다. 피버가 아니면 `false`다. 남은 시간이 0 이하가 되면 피버를 끄고 `ChargedClicks`와 `RemainingSeconds`를 0으로 만든 뒤 `true`를 돌려준다. 음수나 NaN이면 `ArgumentOutOfRangeException`이다(ADR-7).
- `FeverManager.Update`에서 `Tick(Time.deltaTime)`을 부르고, `true`면 `event Action OnFeverEnded`를 낸다. `[DefaultExecutionOrder(-100)]`을 붙여 `Clicker`·`AutoClicker`보다 먼저 `Update`하게 한다(같은 프레임이면 시간 우선, ADR-4). 이 실행 순서는 Play로 눈으로 구분하기 어려우므로, 완료 조건 검증(`ac-verifier`) 단계에서 코드로 확인한다.
- `UI_FeverGauge`가 `OnFeverStarted`에서 `Fill`을 `DurationSeconds` 동안 1→0으로 줄이는 Tween을 걸고, `OnFeverEnded`를 구독해 Tween을 끊고 `Fill` 0, `Percent` "0%" 표시, `Banner` 끄기를 한다. `OnDestroy`에서 Tween을 끊는다(ADR-9, ADR-10).

### 완료 조건

EditMode 테스트

- Given 피버가 아닌 `Fever`, When `Tick(1f)`를 부르면, Then `false`이고 상태는 그대로다.
- Given 피버가 막 시작된 `Fever`, When `Tick(14.9f)`를 부르면, Then `false`이고 `IsActive` true, `RemainingSeconds`는 약 0.1이다.
- Given 피버가 막 시작된 `Fever`, When `Tick(15f)`를 부르면, Then `true`이고 `IsActive` false, `ChargedClicks` 0, `RemainingSeconds` 0, `GaugePercent` 0, `DamageMultiplier` 1이다.
- Given 피버가 막 시작된 `Fever`, When `Tick(20f)`를 부르면, Then `true`이고 위와 같은 상태다.
- Given 피버가 막 시작된 `Fever`, When `Tick(7.5f)`를 두 번 부르면, Then 첫 번째는 `false`, 두 번째는 `true`다.
- Given 피버가 막 끝난 `Fever`, When `Tick(1f)`를 다시 부르면, Then `false`다(끝은 한 번만).
- Given 피버가 끝난 `Fever`, When `TryCharge`를 부르면, Then `true`이고 `ChargedClicks` 1이다.
- Given `Fever`, When `Tick(-1f)` 또는 `Tick(float.NaN)`을 부르면, Then `ArgumentOutOfRangeException`이 난다.

Play로 확인

- Given 피버가 시작됐을 때, Then `Fill`이 15초에 걸쳐 고르게 줄어들고, 그동안 `Percent`는 감춰져 있고 `Banner`는 켜져 있다.
- Given 피버 시작 뒤 15초가 지났을 때, Then `Fill`은 0, `Percent`는 "0%"로 다시 보이고, `Banner`는 꺼진다.
- Given 피버가 끝난 뒤, When 카피바라를 수동으로 누르면, Then 대미지·골드는 1배이고 게이지가 1%가 된다. 오리 공격도 1배다.
- Given 피버 중일 때, When 에디터의 Pause로 몇 초 멈췄다가 다시 진행하면, Then 멈춘 동안 게이지가 줄지 않고, 피버는 멈춘 시간을 빼고 15초 뒤에 끝난다.
- Given 피버가 두 번째로 시작됐을 때, Then 배너 펀치와 게이지 줄어듦이 첫 번째와 같게 다시 재생되고, 배너가 커진 채로 남지 않는다.
- Given 피버 중일 때, When Play를 멈췄다 다시 시작하면, Then 피버는 꺼져 있고 게이지는 0%다.
- Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.
