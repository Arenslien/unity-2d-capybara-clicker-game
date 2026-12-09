# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다.

- Unity 6000.3.22f1, URP 2D Renderer (`Assets/Settings/Renderer2D.asset`)
- 씬은 `Assets/01.Scenes/SampleScene.unity` 하나이며 빌드 설정에 등록된 씬도 이것뿐이다.
- UI 기준 해상도는 1080×2400이다(HUD, UI_Login 프리팹의 Canvas Scaler).

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 게임 서버 저장, 피버 모드, 룰렛
- 만들지 않는 것: 동료 3종과 동료 탭, 상점·결제·광고, 퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어


| 기획의 말       | 코드 이름                                   |
| ----------- | --------------------------------------- |
| 카피바라        | `Capybara`                              |
| 오리의 자동 공격   | `AutoClicker`                           |
| 골드·젬        | `CurrencyType.Gold`, `CurrencyType.Gem` |
| 재화          | `Currency`                              |
| 클릭 파워·자동 파워 | `ClickPower`, `AutoPower`               |
| 업그레이드       | `UpgradeType`, `UpgradeSpec`            |
| 계정          | `Account`, `PlayerId`                   |
| 출석          | `AttendanceManager`                     |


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


| 대상                    | 규칙             | 예                               |
| --------------------- | -------------- | ------------------------------- |
| 클래스·메서드·프로퍼티·이벤트      | PascalCase     | `Capybara`, `Hit`, `ClickPower` |
| private 필드            | `_camelCase`   | `_clickPower`                   |
| 매개변수·지역 변수            | camelCase      | `damage`                        |
| const·static readonly | PascalCase     | `MaxLevel`                      |
| 인터페이스                 | I + PascalCase | `IFeedback`                     |
| 들여쓰기                  | 공백 4칸          |                                 |
| 중괄호                   | 새 줄에서 연다       |                                 |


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
- 인게임 코드(`Assets/02.Scripts/Ingame`)를 다룰 때는 `.claude/rules/ingame.md`를 따른다.
- 아웃게임 코드(`Assets/02.Scripts/Outgame`, `Assets/02.Scripts/UI`)를 다룰 때는 `.claude/rules/outgame.md`를 따른다.



## TDD 이슈 사이클

`docs/features/{기능}/[issues.md](http://issues.md)`의 이슈는 한 이슈씩 이 순서로 만든다. N은 이슈 번호다.

1\. `/test-scenarios N`: 시그니처와 테스트 시나리오를 정한다 (Skill)

2\. `/tdd-red N`: 실패하는 테스트와 stub을 쓴다 (Skill)

3\. `/tdd-green N`: 테스트가 모두 통과하는 만큼만 구현한다 (Skill)

4\. 화면 연결과 Play 확인: Green이 만들지 않은 화면을 연결하고, 「Play로 확인」 완료 조건은 사람이 Play에서 본다

5\. `ac-verifier` 에이전트: 완료 조건을 따로 검증한다. 테스트 통과가 완료 조건 충족은 아니다

6\. `/tdd-refactor N`: 테스트를 지키며 구조를 고친다. 테스트가 깨지면 바로 되돌린다

7\. 커밋

단계마다 사람이 결과를 본다. 사람이 부르지 않은 다음 단계를 스스로 시작하지 않는다.

완료 조건 검증이나 Play에서 빠진 곳이 나오면, EditMode 테스트로 확인할 수 있는 것은 실패하는 테스트부터 더한다(2단계로 돌아간다).