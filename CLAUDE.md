# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다.

- Unity 6000.3.22f1, URP 2D Renderer (`Assets/Settings/Renderer2D.asset`)
- 씬은 `Assets/01.Scenes/SampleScene.unity` 하나이며 빌드 설정에 등록된 씬도 이것뿐이다.
- UI 기준 해상도는 1080×2400이다(HUD, UI_Login 프리팹의 Canvas Scaler).

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 게임 서버 저장
- 만들지 않는 것: 피버, 동료 3종과 동료 탭, 상점·결제·광고, 룰렛·퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | `Capybara` |
| 오리의 자동 공격 | `AutoClicker` |
| 골드·젬 | `CurrencyType.Gold`, `CurrencyType.Gem` |
| 재화 | `Currency` |
| 클릭 파워·자동 파워 | `ClickPower`, `AutoPower` |
| 업그레이드 | `UpgradeType`, `UpgradeSpec` |
| 계정 | `Account`, `PlayerId` |
| 출석 | `AttendanceManager` |

## 인게임 구조

클릭 한 번은 `Clicker`/`AutoClicker` → `Capybara.Hit` → `GameManager`(골드) + `FeedbackContainer`(연출) 순서로 흐른다.

- 때리기
  - `Clicker`(`--- Click ---`의 Clicker 오브젝트): `Pointer.current`의 누름을 뗀 프레임에 화면 좌표를 월드 좌표로 바꾸고, `Physics2D.OverlapPoint`로 `Capybara`를 찾아 `ClickPower`로 때린다. `ClickType.Manual`.
  - `AutoClicker`(씬의 Duck 인스턴스): `_interval`마다 카피바라 위치를 `AutoPower`로 때린다. `ClickType.Auto`.
- `Capybara.Hit(damage, hitPosition, clickType)`: `GameManager.Instance.AddGold`로 골드를 더하고, `ClickInfo`(읽기 전용 구조체: `Damage`, `HitPosition`, `ClickType`)를 만들어 `FeedbackContainer.PlayAllFeedback`에 넘긴다.
- 피드백(`Assets/02.Scripts/Ingame/Feedback`)
  - 모든 타격 연출은 `IFeedback.PlayFeedback(ClickInfo)`를 구현한다. `FeedbackContainer`가 `Awake`에서 자식의 `IFeedback`을 모두 모아 차례로 호출하므로, 새 피드백은 Capybara 프리팹 자식에 붙이기만 하면 된다.
  - Capybara 프리팹 자식: ClickParticle(`ClickParticleFeedback`), CameraShake(`CameraShakeFeedback`), DamageFloat(`DamageFloaterFeedback`), Visual(`ScaleFeedback`, `FlashFeedback`), Sound(`SoundFeedback`).
  - 수동 클릭에만 나와야 하는 연출은 `clickInfo.ClickType`을 확인해 조기 리턴한다.
  - Tween은 DOTween으로 만들고, 다시 재생하기 전에 이전 Tween을 `DOKill`/`Kill`로 끊는다.
- 오브젝트 풀링과 팩토리
  - 자주 생기고 사라지는 오브젝트(대미지 플로터, 클릭 이펙트)는 `Instantiate`/`Destroy` 대신 팩토리에서 꺼내고 돌려준다.
  - `PoolFactory<T>`(`Assets/02.Scripts/Core/Pool`)가 `UnityEngine.Pool.ObjectPool<T>`을 감싼 기반 클래스다. 인스펙터에서 프리팹, 처음 크기, 최대 크기를 정하고, 만든 오브젝트는 팩토리 오브젝트 아래에 둔다.
  - 팩토리는 `PoolFactory<T>`를 상속해 `Create(...)`로 꺼내 쓰고, `OnCreated`에서 풀 오브젝트에 `Release`를 넘긴다. 풀 오브젝트는 할 일이 끝나면 넘겨받은 `Action<T>`을 불러 스스로 돌아간다.
  - `DamageFloaterFactory`(DamageFloat 자식) → `DamageFloater`: Sequence의 `OnComplete`에서 돌아간다.
  - `ClickEffectFactory`(ClickParticle 자식) → `ClickEffect`(`Assets/09.VFX/ClickHitVFX.prefab` 루트): 파티클의 Stop Action을 Callback으로 두고 `OnParticleSystemStopped`에서 돌아간다. Play On Awake는 꺼 둔다.
  - 풀 오브젝트는 다시 꺼낼 때 위치·색·알파·Tween 같은 이전 상태를 처음 값으로 되돌린다.
  - 피드백은 프리팹이 아니라 팩토리를 `[SerializeField]`로 받는다.
- `GameManager`(`SingletonBehaviour<GameManager>`): `ClickPower`, `AutoPower`, 골드·젬을 들고, 재화가 바뀌면 `OnCurrencyChanged`로 알린다. `UI_Currency`가 이를 구독해 표시한다.

## 파일 자리

- 새 에셋은 `Assets` 아래의 번호 폴더(`01.Scenes`, `02.Scripts`, `03.Prefabs`, `04.Sprites`, `05.Animations`, `06.Audio`, `07.Font`, `08.Data`, `09.VFX`)에 둔다. 스크립트는 `Assets/02.Scripts`, 기획 값은 `Assets/08.Data`에 둔다.
- VFX(파티클 프리팹과 그 머티리얼 등)를 직접 만들어야 할 때는 `Assets/09.VFX` 안에 만든다.
- 제공 에셋 팩은 `Assets/AssetStore/Capybara_Clicker_Asset/`에 있다.
  - 프리팹: `02_Prefab/Ingame`(Stage, Capybara, Duck, DamageFloater), `02_Prefab/UI`(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup)
  - `04_Animation`의 클립과 Animator Controller(Capybara, Duck)는 요청 없이 고치지 않는다.
- SampleScene의 Hierarchy는 `--- Manager ---`, `--- Click ---`, `--- Game ---`, `--- UI ---`, `--- Sound ---` 다섯 묶음이다. 새 오브젝트도 맞는 묶음 아래에 둔다.
  - Main Camera와 Global Light 2D는 묶음 밖에 있다.
  - Stage, Capybara, Duck 프리팹은 `--- Game ---`, HUD와 EventSystem은 `--- UI ---`, BGM은 `--- Sound ---` 아래에 있다.
- Capybara 프리팹은 루트에 Box Collider 2D가 있고, 자식 Visual에 Sprite Renderer와 Animator가 있다.
- Unity가 생성한 파일과 폴더(`*.csproj`, `*.sln`, `Library`, `Temp`, `Logs`, `UserSettings`)는 손으로 고치지 않는다. 예외는 커밋 검사용 `Tools/Lint/Lint.csproj`다.
- 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 하고, `.meta` 파일은 에셋과 함께 관리한다.

## UI

- 제공 UI 프리팹과 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. 기본 TMP 글꼴(LiberationSans) 대신 `06_Font`의 `LilitaOne SDF`와 `ONE-Mobile-POP SDF` 에셋을 쓰고, 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System만 쓴다(Player Settings의 Active Input Handling이 Input System 전용). 누름은 `Pointer.current`로 받고 `Input.GetMouseButtonDown`은 쓰지 않는다.
- 액션 파일은 `Assets/Settings/InputSystem_Actions.inputactions`다. EventSystem에는 `InputSystemUIInputModule`을 쓴다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | `Capybara`, `Hit`, `ClickPower` |
| private 필드 | `_camelCase` | `_clickPower` |
| 매개변수·지역 변수 | camelCase | `damage` |
| const·static readonly | PascalCase | `MaxLevel` |
| 인터페이스 | I + PascalCase | `IFeedback` |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 `[SerializeField] private _camelCase`로 쓴다. public 필드를 쓰지 않는다.
- `Awake`, `Update` 같은 Unity 메서드에도 `private`을 적는다.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.
- 기능을 함수로 분리할 때는 1~2단계 깊이까지만 나눈다. 다른 곳에서 재사용하지 않는 코드를 작은 함수로 잘게 쪼개는 과도한 추상화를 하지 않는다.
- 싱글톤은 `_instance`와 `Awake` 중복 검사를 클래스마다 직접 쓰지 않고 `SingletonBehaviour<T>`(`Assets/02.Scripts/Core/SingletonBehaviour.cs`)를 상속한다(예: `public class GameManager : SingletonBehaviour<GameManager>`). 자식에서 `Awake`가 필요하면 `protected override void Awake()`로 쓰고 맨 앞에서 `base.Awake()`를 호출한다.
- 매니저는 UI를 모른다. 매니저 코드에서 UI 클래스·TextMeshPro·uGUI를 참조하거나 UI 메서드를 직접 호출하지 않는다. 값이 바뀌면 매니저는 `event Action`(예: `GameManager.OnCurrencyChanged`)으로 알리기만 하고, UI가 그 이벤트를 구독해 스스로 갱신한다. UI는 `Update`에서 매 프레임 갱신하지 않으며, `Start`에서 구독하고 `OnDestroy`에서 해제한다.

## 커밋 검사

`core.hooksPath`가 `.husky`이고 Husky.Net(`.husky/_/husky.sh`) 방식으로 동작한다.

- pre-commit: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`
  - `Tools/Lint/Lint.csproj`는 `Assets/02.Scripts/**/*.cs`만 포함하는 검사 전용 프로젝트다. UnityEngine을 참조하지 않으므로 통과해도 Unity 컴파일 성공을 뜻하지 않는다.
  - `.editorconfig`는 `Assets/02.Scripts/**.cs`에만 적용되며, 위 코드 규칙 중 들여쓰기·중괄호·접근 제한자·private 필드/const/static readonly 이름을 warning으로 잡아 커밋을 막는다.
- commit-msg: 첫 줄이 `type: 설명` 또는 `type(scope): 설명` 형식이어야 한다. type은 `asset`, `build`, `chore`, `ci`, `docs`, `feat`, `fix`, `perf`, `refactor`, `revert`, `style`, `test` 중 하나다.
- `.husky/*`는 `.gitattributes`에서 LF로 고정되어 있다.
- npm 관련 파일(`package.json`, `package-lock.json`, `node_modules/`)은 `.gitignore` 대상이므로 커밋하지 않는다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 코드를 고친 뒤에는 Unity Console에 컴파일 오류가 없는지 확인한다.
- 커밋·푸시할 변경이 많으면 한 커밋에 몰지 않고 의미 있는 작업 단위(기능 하나, 수정 하나, 에셋 이동 하나 등)로 나눠 커밋한다. 각 커밋이 따로 컴파일되도록 순서를 정한다.
