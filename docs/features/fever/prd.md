# 피버 모드 PRD

- 기준 문서: `spec-fixed.md`(확정 스펙), `spec-original.md`(기능 정의서)
- 상태: ADR 작성(구조 A안 선택), Out of Scope 확정. 이슈는 `issues.md`

---

## 1. 개요

### 배경

카피바라를 계속 누르는 행동에 짧고 굵은 보상을 준다. 수동 클릭으로 피버 게이지를 채우면 잠깐 동안 모든 대미지(곧 버는 골드)가 두 배가 된다.

### 목표

- 수동 클릭마다 피버 게이지가 차는 것이 화면에 보인다.
- 게이지가 가득 차면 피버 모드가 시작되고 「FEVER MODE」 배너가 뜬다.
- 피버 동안 수동 클릭과 오리 자동 공격의 대미지가 두 배가 된다.
- 피버가 얼마나 남았는지 게이지로 보이고, 끝나면 게이지가 비고 배너가 사라진다.
- 클릭 수·피버 시간·배율을 코드 수정 없이 기획 값 에셋으로 조정할 수 있다.

### 핵심 규칙 요약

| 항목 | 규칙 |
| --- | --- |
| 게이지 채우기 | 수동 클릭(`ClickType.Manual`)만 1칸씩. 오리 자동 공격은 채우지 않음 |
| 피버 시작 | 수동 클릭 100번으로 게이지가 가득 차는 즉시 |
| 피버 효과 | 15초 동안 수동·자동 대미지 2배(골드·플로터 숫자도 2배) |
| 처리 순서 | 대미지 계산 → 게이지 채우기. 100번째 클릭은 1배 |
| 피버 중 클릭 | 게이지를 채우지 않음. 끝나면 0부터 다시 |
| 끝 경계 | 15초가 지난 뒤 타격은 1배. 같은 프레임이면 끝난 것으로 봄 |
| 시간 기준 | 게임 시간(`Time.deltaTime`). 앱이 멈추면 피버 시간도 멈춤 |
| 저장 | 하지 않음. `GameScene`에 들어올 때마다 게이지 0, 피버 꺼짐 |
| 화면 | 피버 중 `Fill`이 15초 동안 1→0, `Percent` 감춤, `Banner` 켜짐 + 스케일 펀치 |
| 기획 값 | 클릭 수 100 / 피버 시간 15초 / 배율 2 (`Assets/08.Data`의 SO 하나) |

### 성공 기준

- TODO(근거가 될 지표나 목표 수치를 아직 받지 않았다)

---

## 2. 사용자 스토리

| ID | 사용자 스토리 | 인수 조건 |
| --- | --- | --- |
| US-1 | 플레이어로서, 카피바라를 누를 때마다 피버 게이지가 차는 것을 보고 싶다. | 수동 클릭 N번(0~99)이면 `Fill`이 N/100, `Percent`가 "N%"다. 오리 자동 공격으로는 바뀌지 않는다. |
| US-2 | 플레이어로서, 게이지가 가득 차면 피버 모드가 시작되는 것을 바로 알고 싶다. | 100번째 수동 클릭에서 피버가 시작되고, `Banner`가 켜지며 스케일 펀치가 한 번 재생된다. |
| US-3 | 플레이어로서, 피버 동안 더 많은 골드를 벌고 싶다. | 피버 동안 수동 클릭과 오리 자동 공격의 대미지가 2배가 되고, 버는 골드와 플로터 숫자도 2배다. 게이지를 채운 100번째 클릭은 1배다. |
| US-4 | 플레이어로서, 피버가 얼마나 남았는지 게이지로 보고 싶다. | 피버가 시작되면 `Fill`이 15초 동안 1에서 0으로 줄어들고, 그동안 `Percent`는 감춰진다. |
| US-5 | 플레이어로서, 피버가 끝나면 다시 게이지를 채워 다음 피버를 노리고 싶다. | 15초가 지나면 피버가 끝나고 `Fill` 0, `Percent` "0%", `Banner` 꺼짐이 된다. 피버 동안 누른 클릭은 게이지를 채우지 않는다. |
| US-6 | 플레이어로서, 앱을 잠시 내렸다 돌아와도 남은 피버 시간이 이어지길 원한다. | 앱이 멈춘 동안 피버 시간은 흐르지 않고, 돌아오면 남은 시간부터 이어진다. |
| US-7 | 기획자로서, 클릭 수·피버 시간·배율을 코드를 고치지 않고 조정하고 싶다. | 세 값이 `Assets/08.Data`의 기획 값 에셋 하나에 있고, 클릭 수·시간이 0 이하이거나 배율이 1 이하이거나 에셋이 없으면 `Awake`에서 예외가 난다. |

---

## 3. 기술 결정

ADR 형식으로 기록한다. 각 항목은 Context / Decision / Alternatives / Consequences로 채운다.

전체 구조는 ADR-6에서 정했다. ADR-1, 2, 4, 5는 질의응답에서 정한 피버 규칙이다. ADR-6의 구조 선택으로 정해지는 결정이 아니고, 추천안을 고르면서 고른 근거를 따로 듣지 못했다. 그래서 결정 내용은 `spec-fixed.md`를 따르고 ADR 본문은 아직 비워 둔다. 그 규칙이 구조 안에서 구현되는 자리는 ADR-6 Decision에 적었다.

### ADR-1. 게이지는 수동 클릭으로만 채운다

- **Context**: TODO. 질의응답에서 정한 규칙이며 ADR-6의 구조 선택으로 정해지지 않는다. 결정 내용은 `spec-fixed.md` 1장 "게이지 채우기"에 있다. 추천안을 골랐지만 고른 근거를 따로 듣지 못해 근거 정리는 따로 작성한다. 구현 자리는 ADR-6(`Capybara.Hit`에서 `ClickType.Manual`일 때만 `FeverManager.TryCharge`)이다.
- **Decision**: TODO. 위와 같음
- **Alternatives**: TODO. 위와 같음
- **Consequences**: TODO. 위와 같음

### ADR-2. 피버 배율을 수동 클릭과 오리 자동 공격 모두에 적용한다

- **Context**: TODO. 질의응답에서 정한 규칙이며 ADR-6의 구조 선택으로 정해지지 않는다. 결정 내용은 `spec-fixed.md` 1장 "피버 효과"에 있다. 근거 정리는 따로 작성한다. 구현 자리는 ADR-6(`Capybara.Hit`에서 `ClickType`과 상관없이 대미지에 `FeverManager.DamageMultiplier`를 곱함)이다.
- **Decision**: TODO. 위와 같음
- **Alternatives**: TODO. 위와 같음
- **Consequences**: TODO. 위와 같음

### ADR-3. 기획 값(클릭 수·피버 시간·배율)을 ScriptableObject 에셋 하나로 관리한다

- **Context**: 기획 값 세 개와 그 자리(`Assets/08.Data`의 SO)는 질의응답에서 정했다(`spec-fixed.md` 2장). ADR-6에서 업그레이드·출석과 같은 모양을 골랐으므로, 기획 값도 `UpgradeSpec`·`AttendanceRewardSpec`처럼 `[Serializable]` 값 클래스와 그것을 담는 SO여야 한다. 다만 피버의 기획 값은 목록이 아니라 한 줄뿐이다.
- **Decision**:
  - `FeverSpec`(`[Serializable]` class)을 `Outgame/Fever/4.Domain/`에 둔다. 필드는 `[SerializeField] private int _requiredClicks`, `float _durationSeconds`, `double _damageMultiplier`이고, 읽기 프로퍼티는 `RequiredClicks`, `DurationSeconds`, `DamageMultiplier`다.
  - `AttendanceRewardSpec`처럼 빈 생성자(Unity 직렬화용)와 값 생성자 `FeverSpec(int requiredClicks, float durationSeconds, double damageMultiplier)`(테스트용)를 둔다. 값 생성자는 검사하지 않고 그대로 담는다.
  - `FeverSpecSO : ScriptableObject`(`[CreateAssetMenu(fileName = "FeverSpec", menuName = "Capybara Clicker/Fever Spec")]`)가 `[SerializeField] private FeverSpec _spec`을 들고 `FeverSpec Spec`으로 내보낸다. 에셋은 `Assets/08.Data/FeverSpec.asset`(100 / 15 / 2)이다.
  - `FeverManager`가 `[SerializeField] private FeverSpecSO _spec`으로 받는다. `Awake`에서 비어 있으면 `InvalidOperationException`을 던진다.
  - 값 검사는 `Fever` 생성자가 맡는다(`Upgrade` 생성자가 `UpgradeSpec`을 검사하는 것과 같다). `spec`이 null이면 `ArgumentNullException`이다. `RequiredClicks <= 0`, `!(DurationSeconds > 0)`, `!(DamageMultiplier > 1)`이면 `ArgumentException`이다(NaN도 걸리도록 부정형으로 비교한다). 생성자는 `FeverManager.Awake`에서 부르므로 잘못된 값은 `Awake`에서 예외가 된다.
- **Alternatives**:
  - 목록 테이블 SO(`FeverSpecTableSO`, `List<FeverSpec>`): 기존 `…TableSO` 이름과 더 비슷하다는 장점이 있다. 하지만 줄이 하나뿐이라 "정확히 한 줄인지" 검사만 늘어나서 고르지 않았다.
  - SO에 세 필드를 직접 두기(`FeverSpec` 없이): 파일이 하나 줄어든다는 장점이 있다. 하지만 `Fever`가 `ScriptableObject`를 받게 되어 테스트마다 `ScriptableObject.CreateInstance`로 에셋을 만들어야 하고, 값 생성자를 쓸 수 없어 고르지 않았다.
  - 매니저의 `[SerializeField]`나 코드 상수: 질의응답에서 제외했다(`08.Data` 규칙과 어긋나거나 조정할 때 코드를 고쳐야 한다).
- **Consequences**:
  - 좋은 점: 기획자가 Inspector에서 값을 조정하고, 잘못된 값은 게임 시작 때 바로 드러난다.
  - 좋은 점: 테스트는 값 생성자로 `FeverSpec`을 만들어 SO 없이 엔티티 규칙과 검사를 확인한다.
  - 단점: Inspector에서 값이 `FeverSpecSO` 안의 `Spec` 아래로 한 단계 접혀 보인다.
  - 단점: `Fever`가 `FeverSpec` 참조를 들고 있으므로, Play 중에 Inspector에서 값을 바꾸면 검사 없이 바로 반영된다(업그레이드도 같다).
  - 단점: 시간은 `float`(`Time.deltaTime`과 맞춤), 배율은 `double`(대미지와 맞춤)이라 한 기획 값 안에 숫자 타입이 섞인다.

### ADR-4. 처리 순서: 대미지 계산 뒤 게이지 채우기, 끝 경계는 시간 우선

- **Context**: TODO. 질의응답에서 정한 규칙이며 ADR-6의 구조 선택으로 정해지지 않는다. 결정 내용은 `spec-fixed.md` 1장 "순서와 경계"에 있다. 근거 정리는 따로 작성한다. 구현 자리는 ADR-6(`Capybara.Hit`의 단계 순서, `FeverManager`의 `[DefaultExecutionOrder]`)과 ADR-7(`Fever.Tick`의 0 이하 판정)이다.
- **Decision**: TODO. 위와 같음
- **Alternatives**: TODO. 위와 같음
- **Consequences**: TODO. 위와 같음

### ADR-5. 피버 중 클릭은 게이지를 채우지 않는다

- **Context**: TODO. 질의응답에서 정한 규칙이며 ADR-6의 구조 선택으로 정해지지 않는다. 결정 내용은 `spec-fixed.md` 1장 "게이지 채우기"에 있다. 근거 정리는 따로 작성한다. 구현 자리는 ADR-6(`Fever.TryCharge`가 피버 중이면 `false`)이다.
- **Decision**: TODO. 위와 같음
- **Alternatives**: TODO. 위와 같음
- **Consequences**: TODO. 위와 같음

### ADR-6. 전체 구조: 파일, 폴더, 이름 구성

- **Context**:
  - 피버는 수동 클릭과 오리 공격 모두에 끼어드는 규칙이다. 그런데 `.claude/rules/ingame.md`는 "골드와 클릭·자동 파워는 아웃게임 매니저가 맡고, 인게임은 매니저의 공개 메서드·프로퍼티만 부른다"고 정한다.
  - 피버는 저장하지 않는다(ADR-8). `.claude/rules/outgame.md`의 구조는 "저장되는 게임 상태"를 위한 것이라 엄밀히는 대상이 아니다.
  - 이 프로젝트는 TDD 이슈 사이클(`CLAUDE.md`)을 쓰므로, 규칙(100번째는 1배, 피버 중 충전 무시, 15초 경계)을 EditMode 테스트로 확인할 수 있는 곳에 모아야 한다.
  - 세 구조를 비교했다. A. Outgame 도메인형(업그레이드·출석 모양), B. Ingame 컴포넌트형(`AutoClicker` 모양), C. 값 객체 + 피드백 파이프라인형(`IFeedback` 모양).
  - 사람이 A안을 골랐다. 고른 이유는 따로 밝히지 않았으므로, 아래 근거는 비교 때 낸 추천 이유다. EditMode로 확인할 수 있는 범위가 가장 넓고, 처리 순서가 `Capybara.Hit` 한 곳에 드러나며, 기존 기능과 폴더 모양이 같다.
- **Decision**: A안. 업그레이드·출석과 같은 모양으로 만들고, 저장하지 않으므로 `5.Repository`와 `2.UseCase`는 두지 않는다.

  | 계층 | 위치 | 파일(타입) | 하는 일 |
  | --- | --- | --- | --- |
  | 4.Domain | `Assets/02.Scripts/Outgame/Fever/4.Domain/` | `Fever` | 엔티티. 채운 클릭 수(`ChargedClicks`), 남은 시간(`RemainingSeconds`), 켜짐 여부(`IsActive`)를 든다. `bool TryCharge()`(피버 중이면 `false`. 채운 뒤 `RequiredClicks`에 닿으면 피버를 켜고 남은 시간을 `DurationSeconds`로 채움)와 `bool Tick(float deltaTime)`(이번에 피버가 끝났으면 `true`. 끝나면 클릭 수와 남은 시간을 0으로, ADR-7)으로만 바뀐다. 읽기는 `DamageMultiplier`(피버 중이면 기획 배율, 아니면 1), `GaugeRatio`(0~1), `GaugePercent`(내림 정수 0~100), `RequiredClicks`, `DurationSeconds`. 생성자에서 기획 값을 검사한다(ADR-3) |
  | | | `IReadOnlyFever` | 엔티티를 바깥(UI)에 내보내는 읽기 전용 인터페이스(`IReadOnlyUpgrade`와 같은 역할) |
  | | | `FeverSpec`, `FeverSpecSO` | 기획 값(ADR-3) |
  | 3.Manager | `Outgame/Fever/3.Manager/` | `FeverManager` | `SingletonBehaviour<FeverManager>`. `Fever`를 유일하게 든다. `Awake`에서 기획 값 확인 뒤 `new Fever(spec)`(항상 클릭 0, 꺼짐, ADR-8). `Update`에서 `Tick(Time.deltaTime)`이 `true`면 `OnFeverEnded`를 낸다. `[DefaultExecutionOrder(-100)]`으로 `Clicker`·`AutoClicker`보다 먼저 `Update`해, 같은 프레임이면 시간이 먼저 흐른다(ADR-4) |
  | Ingame | `Assets/02.Scripts/Ingame/Capybara/` | `Capybara`(고침) | `Hit`: ① `damage × FeverManager.Instance.DamageMultiplier`로 최종 대미지를 만든다 → ② 그만큼 골드를 더한다 → ③ 최종 대미지로 `ClickInfo`를 만들어 피드백에 넘긴다 → ④ `ClickType.Manual`이면 `FeverManager.Instance.TryCharge()`. 시그니처는 그대로이고, `Clicker`·`AutoClicker`는 고치지 않는다 |
  | 1.Presentation | `Assets/02.Scripts/UI/Fever/` | `UI_FeverGauge` | 매니저의 세 이벤트를 `Start`에서 구독하고 `OnDestroy`에서 해제한다. `Fill`·`Percent` 표시와 `Fill` 줄이기 Tween(ADR-9), 배너 켜고 끄기와 펀치(ADR-10) |
  | 기획 값 | `Assets/08.Data/` | `FeverSpec.asset` | 100 / 15 / 2 |
  | 테스트 | `Assets/02.Scripts/Tests/Editor/` | `FeverTests` | `Fever` 엔티티 EditMode 테스트(충전, 시작, 피버 중 충전 무시, `Tick` 경계, 배율, 퍼센트, 기획 값 검사) |
  | 씬 | `Assets/01.Scenes/GameScene.unity` | `--- Manager ---/FeverManager` | 새 GameObject에 `FeverManager`를 붙이고 `FeverSpec.asset`을 연결한다 |
  | | | `--- UI ---/HUD/UI_FeverGauge` | 이미 배치된 인스턴스에 `UI_FeverGauge` 컴포넌트를 붙이고 `Fill`·`Percent`·`Banner`를 연결한다. 프리팹 원본은 고치지 않는다(출석 ADR-11과 같은 방식) |

  - 매니저가 내는 이벤트: `event Action OnFeverGaugeChanged`(충전으로 클릭 수가 바뀌면), `event Action OnFeverStarted`(충전으로 피버가 켜지면. 같은 충전에서 `OnFeverGaugeChanged` 다음에 낸다), `event Action OnFeverEnded`(`Tick`으로 피버가 끝나면). UI는 이벤트를 받으면 `Fever`를 읽는다(`CurrencyManager.OnCurrencyChanged`와 같은 모양).
  - 매니저가 내놓는 읽기: `IReadOnlyFever Fever`, `double DamageMultiplier`. 바꾸는 메서드: `bool TryCharge()`(`UpgradeManager.TryLevelUp`과 같은 모양. 성공하면 알린다).
  - 매니저끼리는 부르지 않는다. `FeverManager`는 `AccountManager`·`CurrencyManager`·`UpgradeManager`를 참조하지 않고, 대미지와 골드를 잇는 일은 `Capybara.Hit`가 한다.
  - 이미 커밋된 코드 가운데 `Capybara.cs`만 고친다. `Clicker`, `AutoClicker`, 피드백, 다른 매니저, 제공 프리팹 원본은 그대로 쓴다.
- **Alternatives**:
  - B. Ingame 컴포넌트형(`Ingame/Fever/FeverController` 하나가 필드·규칙·시간·이벤트를 모두 듦): 파일이 가장 적고 `AutoClicker`처럼 읽기 쉽다는 장점이 있다. 하지만 규칙이 MonoBehaviour 안에 있어 EditMode로 확인할 수 있는 것이 기획 값 검사 정도뿐이고, `ingame.md`의 "파워·골드 관련은 아웃게임 매니저" 흐름에서 벗어나서 고르지 않았다.
  - C. 값 객체 + 피드백 파이프라인형(`readonly struct FeverGauge`, 배율은 `Clicker`·`AutoClicker`에서, 충전은 `FeverChargeFeedback : IFeedback`): `Capybara.cs`를 고치지 않고 자식으로 꽂기만 하면 된다는 장점이 있다. 하지만 `IFeedback`은 타격 연출용인데 게임 규칙(충전)이 섞이고, 배율 적용이 두 곳으로 갈라지며, "대미지 → 충전" 순서가 피드백 호출 순서에 숨는다. 제공 Capybara 프리팹도 고쳐야 해서 고르지 않았다.
- **Consequences**:
  - 좋은 점: 피버 규칙이 `Fever` 엔티티 하나에 모여, 경계 경우(99·100번째, 피버 중 충전, 정확히 15초, 시간 초과)를 EditMode 테스트로 모두 확인할 수 있다.
  - 좋은 점: 배율 적용과 충전이 `Capybara.Hit` 한 곳에 있어 처리 순서(ADR-4)가 코드에 그대로 드러나고, 수동·자동 모두 2배(ADR-2)가 한 줄로 끝난다.
  - 좋은 점: 업그레이드·출석과 폴더 모양이 같고, 필요 없는 계층 폴더를 만들지 않는다는 `outgame.md` 규칙을 그대로 따른다.
  - 단점: `outgame.md`는 "저장되는 게임 상태"를 위한 구조인데, 저장하지 않고 인게임에서만 효과가 있는 피버를 `Outgame` 폴더에 둔다. 규칙 문장의 대상 범위와 어긋난다.
  - 단점: `Capybara.Hit`가 `FeverManager`에 의존하게 된다. 씬에 `FeverManager`가 없으면 첫 타격에서 `NullReferenceException`이 난다(`CurrencyManager` 의존과 같은 성격).
  - 단점: 매니저에는 테스트용 주입(`Initialize`)을 두지 않는다. 그래서 이벤트 순서, `Capybara.Hit` 순서, `[DefaultExecutionOrder]`에 따른 같은 프레임 경계, UI 표시는 Play로만 확인한다.
  - 단점: outgame 규칙의 "엔티티는 식별자로 같음을 비교한다"를 따르지 않는다. 피버는 게임에 하나뿐이라 식별자가 없다(출석 ADR-6과 같다).
  - 단점: `spec-fixed.md` 5장의 설계 초안에는 `IReadOnlyFever`, `[DefaultExecutionOrder]`, 이벤트 이름이 없다. 이 PRD가 우선한다.

### ADR-7. 피버 시간을 게임 시간(`Time.deltaTime`)으로 센다

- **Context**: 게임 시간 기준은 질의응답에서 정했다(`spec-fixed.md` 1장 "시간 기준"). ADR-6에서 규칙을 `Fever` 엔티티에 모으기로 했다. 그런데 4.Domain 코드는 Unity API(`Time`)를 쓰지 않으므로, 흐른 시간을 바깥에서 넣어 줘야 한다.
- **Decision**:
  - `Fever.Tick(float deltaTime)`이 흐른 시간을 인자로 받는다. `deltaTime`이 음수이거나 NaN이면 `ArgumentOutOfRangeException`을 던진다. 피버가 꺼져 있으면 아무것도 하지 않고 `false`다.
  - 남은 시간에서 `deltaTime`을 빼서 **0 이하가 되면** 피버를 끝내고 `true`를 돌려준다. 정확히 15초가 흐른 순간 끝나므로, 그 뒤의 타격은 1배다.
  - `FeverManager.Update`가 `Time.deltaTime`을 넘긴다. 앱 일시정지·복귀용 콜백(`OnApplicationPause` 등)은 두지 않는다. 앱이 멈추면 `Update`도 멈추고, 복귀한 첫 프레임의 `Time.deltaTime`은 Unity의 `Time.maximumDeltaTime`(기본 약 0.33초)으로 잘리므로 멈춘 동안의 시간이 흐르지 않는다.
  - UI의 게이지 Tween도 DOTween 기본값(게임 시간)으로 돌린다. `SetUpdate(true)`(실제 시간)는 쓰지 않는다.
- **Alternatives**:
  - 출석의 `IClock`(실제 시각)을 쓰기: 질의응답에서 제외했다. 앱이 멈춘 동안 피버만 흘러 보상을 잃고, 시계 조작 대응이 필요해진다.
  - 코루틴 `WaitForSeconds(15)`로 끝내기: 코드가 짧다는 장점이 있다. 하지만 남은 시간이 엔티티 밖에 있어 경계를 EditMode로 확인할 수 없어 고르지 않았다.
- **Consequences**:
  - 좋은 점: `Tick(14.9f)`, `Tick(15f)`, `Tick(20f)`처럼 시간 경계를 EditMode 테스트로 확인할 수 있다.
  - 좋은 점: 앱 일시정지 처리 코드가 없다.
  - 단점: `Time.timeScale`을 바꾸면 피버도 따라 느려지거나 빨라진다. 지금은 `timeScale`을 바꾸는 코드가 없다.
  - 단점: 엔티티의 시간과 게이지 Tween은 따로 흐르는 시계라, 끝나는 순간 화면과 판정이 한 프레임쯤 어긋날 수 있다. 끝 이벤트에서 게이지를 0으로 맞춰 보정한다(ADR-9).
  - 단점: 앱 일시정지 동작은 실제 기기나 에디터 일시정지로 Play에서만 확인한다.

### ADR-8. 피버 상태를 저장하지 않는다

- **Context**: 저장하지 않기로 질의응답에서 정했다(`spec-fixed.md` 3장). ADR-6의 구조에서 Repository 계층을 둘지가 이 결정으로 정해진다. 기존 Outgame 매니저는 모두 `Awake`에서 계정을 확인하고 계정별 저장소를 만든다.
- **Decision**:
  - `IFeverRepository`와 `5.Repository` 폴더를 만들지 않는다.
  - `FeverManager.Awake`는 저장소 없이 항상 `new Fever(spec)`(클릭 0, 꺼짐)으로 시작한다.
  - `FeverManager`는 `AccountManager`를 참조하지 않고 로그인 확인도 하지 않는다. 로그인하지 않은 채 `GameScene`이 열리면 다른 매니저가 `LoginScene`을 여는 동안 `FeverManager`는 그냥 만들어졌다가 씬과 함께 사라진다.
- **Alternatives**:
  - 채운 클릭 수만 계정별 PlayerPrefs에 저장: 진행도를 잃지 않는다는 장점이 있다. 하지만 클릭마다 저장이 하나 더 생기고, 피버 중에 나갔을 때의 규칙을 새로 정해야 하며, 저장소·깨진 값 처리가 붙어서 질의응답에서 제외했다.
  - 남은 피버 시간까지 저장: 꺼져 있던 시간 계산과 시계 조작 대응이 필요해(출석과 같은 문제) 질의응답에서 제외했다.
- **Consequences**:
  - 좋은 점: 파일이 적고, 계정 전환·저장 실패·깨진 값 처리가 없다.
  - 좋은 점: 매니저가 다른 매니저에 의존하지 않아 씬 로드 순서에 영향을 받지 않는다.
  - 단점: 99번까지 채우고 씬을 나가면 진행도를 잃는다. 피버 중에 나가면 남은 피버도 잃는다.
  - 단점: 나중에 저장을 더하려면 `Fever` 생성자에 상태 인자를 더하고 저장소 계층을 새로 만들어야 한다.

### ADR-9. 피버 중 게이지를 DOTween으로 줄이고 `Percent`를 감춘다

- **Context**: 피버 중 게이지가 남은 시간만큼 줄어들고 `Percent`를 감추기로 질의응답에서 정했다(`spec-fixed.md` 4장). `CLAUDE.md`는 "UI는 `Update`에서 매 프레임 갱신하지 않고 이벤트로만 갱신한다"고 정한다. ADR-6에서 매니저는 충전·시작·끝만 이벤트로 알리고, 남은 시간을 매 프레임 알리지 않는다.
- **Decision**: `UI_FeverGauge`(`[SerializeField] private Image _fill`, `TextMeshProUGUI _percentText`, `RectTransform _banner`)가 다음처럼 갱신한다.
  - `Start`: 세 이벤트를 구독하고 지금 상태를 한 번 표시한다(`Fill` 0, "0%", 배너 꺼짐).
  - `OnFeverGaugeChanged`: `_fill.fillAmount = Fever.GaugeRatio`, `_percentText.text = $"{Fever.GaugePercent}%"`.
  - `OnFeverStarted`: `_fill.DOKill()` → `fillAmount = 1` → `_fill.DOFillAmount(0f, Fever.DurationSeconds).SetEase(Ease.Linear)`. `_percentText.gameObject.SetActive(false)`. 배너는 ADR-10.
  - `OnFeverEnded`: `_fill.DOKill()` → `fillAmount = 0`. `_percentText`를 켜고 "0%". 배너는 끈다.
  - `OnDestroy`: 구독을 해제하고 `_fill`과 `_banner`의 Tween을 끊는다.
  - 퍼센트의 내림 계산은 UI가 아니라 `Fever.GaugePercent`가 한다.
- **Alternatives**:
  - 매니저가 남은 시간 이벤트를 매 프레임 내기: 화면과 판정이 정확히 같아진다는 장점이 있다. 하지만 UI가 사실상 매 프레임 갱신되어 규칙의 취지와 어긋나서 고르지 않았다.
  - UI `Update`에서 `RemainingSeconds`를 읽기: 규칙 위반이라 고르지 않았다.
  - `Percent`를 "FEVER"로 바꾸거나 남은 퍼센트를 함께 줄이기: 질의응답에서 제외했다.
- **Consequences**:
  - 좋은 점: UI에 `Update`가 없고, 게이지가 부드럽게 줄어든다.
  - 좋은 점: 퍼센트 계산을 EditMode로 확인할 수 있다.
  - 단점: Tween 시간과 엔티티 시간이 따로 흘러, 끝나는 순간 한 프레임쯤 어긋날 수 있다. 끝 이벤트에서 0으로 맞춰 보정한다.
  - 단점: 피버 시간을 늘리거나 줄이는 기능이 생기면 Tween을 다시 걸어야 한다(지금은 범위 밖).
  - 단점: 화면 표시는 Play로만 확인한다.

### ADR-10. 피버 시작 때 배너 스케일 펀치를 재생한다

- **Context**: 배너가 켜질 때 스케일 펀치를 한 번 재생하기로 질의응답에서 정했다. 정의서에는 없는 연출이다. `Banner`는 프리팹에서 꺼져 있다. 기존 `ScaleFeedback`이 `DOPunchScale`로 같은 연출을 하고, 연출 값은 `[SerializeField]`로 두며, 다시 재생하기 전에 `DOKill`로 끊는다.
- **Decision**:
  - `OnFeverStarted`: `_banner.gameObject.SetActive(true)` → `_banner.DOKill()` → `_banner.localScale = Vector3.one` → `_banner.DOPunchScale(Vector3.one * _bannerPunchScale, _bannerPunchDuration, _bannerPunchVibrato, _bannerPunchElasticity)`.
  - `OnFeverEnded`: `_banner.DOKill()` → `localScale = Vector3.one` → `SetActive(false)`. 끝날 때는 연출하지 않는다.
  - 펀치 값 네 개는 `UI_FeverGauge`의 `[SerializeField]`(Header "배너 펀치 (DOPunchScale)")로 둔다. 기획 값(`FeverSpec`)에 넣지 않는다. 시작 값은 `ScaleFeedback`과 같은 값으로 두고, 화면 연결 단계에서 사람이 Play로 보고 조정한다.
- **Alternatives**:
  - Animator와 애니메이션 클립: 디자이너가 곡선을 직접 다듬을 수 있다는 장점이 있다. 하지만 새 애니메이션 에셋과 Animator가 필요하고 기존 손맛 연출(DOTween)과 방식이 달라 고르지 않았다.
  - 펀치 값을 `FeverSpec`에 두기: 기획 값과 화면 연출이 섞여 고르지 않았다(출석 ADR-9에서 아이콘을 테이블에 넣지 않은 것과 같은 이유).
- **Consequences**:
  - 좋은 점: 새 에셋 없이 기존 DOTween 방식으로 만든다.
  - 좋은 점: 펀치 전에 크기를 1로 되돌려, 연출이 겹쳐 배너가 커진 채 남는 일을 막는다.
  - 단점: 정의서에 없는 연출을 더한 것이다(질의응답에서 정함).
  - 단점: 연출 값이 씬 인스턴스의 컴포넌트에 있어, 다른 씬에 게이지를 놓으면 다시 맞춰야 한다.
  - 단점: Play로만 확인한다.

---

## 4. Out of Scope

질의응답에서 넣지 않기로 한 것

- 게이지 진행도·피버 상태 저장과 계정별 유지(질문 6)
- 오리 자동 공격으로 게이지 채우기(질문 1)
- 피버 중 다음 게이지 미리 채우기, 연속 피버(질문 5 부가)
- 앱이 꺼져 있거나 백그라운드인 동안 피버 시간이 흐르는 것, 백그라운드로 가면 피버를 끝내는 것(질문 7)
- 남은 피버 시간을 초·퍼센트 숫자로 표시, `Percent`를 "FEVER"로 바꾸기(질문 5 보충)
- 배너 펀치 외 피버 연출: 사운드, 파티클, 화면 효과, 대미지 플로터 색 변경(질문 9)

명세에 없어서 제외한 것

- 누르지 않을 때 게이지가 저절로 줄어드는 것
- 피버가 끝날 때의 배너 연출(사라지는 Tween 등)
- 피버 배율·시간·필요 클릭 수를 바꾸는 업그레이드
- `Time.timeScale` 변경(일시정지 메뉴, 슬로 모션 등)에 대한 별도 대응

프로젝트 범위 밖(`CLAUDE.md` "만들지 않는 것") 가운데 피버와 맞닿는 것

- 동료 3종: 동료 대미지에 피버 배율 적용
- 보너스 카피바라: 다른 타격 대상의 피버 충전·배율
- 상점·결제·광고: 광고 시청으로 피버 연장·즉시 발동
- 룰렛·퀘스트: "피버 N회 발동" 같은 퀘스트 조건
- 통계 화면: 피버 발동 횟수·피버로 번 골드 집계

---

## 5. 용어 정의

| 용어 | 뜻 | 코드 이름 |
| --- | --- | --- |
| 피버 모드(피버) | 게이지가 가득 찬 뒤 정해진 시간 동안 대미지가 배율만큼 커지는 상태 | `Fever`, `IReadOnlyFever`, `FeverManager`, `Fever.IsActive` |
| 피버 게이지 | 수동 클릭으로 차는 진행도. 가득 차면 피버가 시작된다 | `Fever.ChargedClicks`, `GaugeRatio`, `GaugePercent`. 화면은 `UI_FeverGauge`의 `Gauge` |
| 채우기(충전) | 수동 클릭 한 번으로 게이지를 한 칸 올리는 것 | `Fever.TryCharge`, `FeverManager.TryCharge` |
| 필요 클릭 수 | 게이지를 가득 채우는 수동 클릭 수(100) | `FeverSpec.RequiredClicks` |
| 피버 시간 | 피버가 이어지는 게임 시간(15초) | `FeverSpec.DurationSeconds`, `Fever.RemainingSeconds` |
| 대미지 배율 | 피버 동안 대미지에 곱하는 값(2). 피버가 아닐 때는 1 | `FeverSpec.DamageMultiplier`, `Fever.DamageMultiplier` |
| 피버 기획 값 | 필요 클릭 수·피버 시간·대미지 배율을 담은 에셋 | `FeverSpec`, `FeverSpecSO`, `Assets/08.Data/FeverSpec.asset` |
| 수동 클릭 | 사람이 카피바라를 누른 타격 | `ClickType.Manual`, `Clicker` |
| 오리 자동 공격 | 오리가 간격마다 카피바라를 때리는 타격 | `ClickType.Auto`, `AutoClicker` |
| 대미지 | 한 번 때린 값. 그만큼 골드를 번다 | `Capybara.Hit`의 `damage`, `ClickInfo.Damage` |
| 배너 | 피버 동안 켜지는 「FEVER MODE」 표시 | `UI_FeverGauge`의 `Banner`/`Label` |
| 게이지 표시 | 게이지 채움 이미지와 퍼센트 글자 | `UI_FeverGauge`의 `Fill`, `Percent` |
| 스케일 펀치 | 배너가 켜질 때 크기가 튀었다 돌아오는 DOTween 연출 | DOTween `DOPunchScale` |
