---
paths:
  - "Assets/02.Scripts/Outgame/**"
  - "Assets/02.Scripts/UI/**"
---

## 아웃게임 구조

재화·업그레이드·계정·출석처럼 저장되는 게임 상태를 다루는 기능은 모두 이 구조를 따른다.

### 폴더

- 기능(도메인)마다 `Assets/02.Scripts/Outgame/<도메인>/` 폴더를 하나 두고, 그 아래를 계층 번호 폴더 `2.UseCase`, `3.Manager`, `4.Domain`, `5.Repository`로 나눈다. 필요 없는 계층 폴더는 만들지 않는다(예: Currency에는 `2.UseCase`가 없다).
- 1.Presentation(UI)만 따로 `Assets/02.Scripts/UI/<도메인>/`에 둔다. 도메인 폴더 이름은 Outgame과 UI에서 같게 맞춘다.
- 기획 값 에셋(ScriptableObject 테이블)은 `Assets/08.Data`에, 그 타입은 `4.Domain`에 둔다.

### 계층이 맡는 일

- 1.Presentation(UI): 값을 보여 주고 사용자 입력을 받는다. 상태를 직접 바꾸지 않고, 행동은 UseCase나 Manager의 공개 메서드로 넘긴다. 매니저의 `event Action`을 `Start`에서 구독하고 `OnDestroy`에서 해제하며, `Update`에서 매 프레임 갱신하지 않는다.
- 2.UseCase: 사용자 행동 하나(예: 업그레이드 구매)를 클래스 하나로 만든다. 여러 매니저를 묶어 순서대로 부르는 곳이며, 할 수 있는지(`CanExecute`)와 실행(`Execute`)을 나눠 내놓는다.
- 3.Manager: 도메인의 상태(엔티티·잔액)를 들고 있는 유일한 곳이다. `SingletonBehaviour<T>`를 상속하고, `Awake`에서 저장소로 불러오며, 상태를 바꾼 뒤 저장하고 `event Action`으로 알린다. UI 클래스·TextMeshPro·uGUI는 참조하지 않는다.
- 4.Domain: 값 객체·엔티티·열거형·기획 값·저장소 인터페이스를 둔다. 규칙과 계산(비용, 효과, 검증)은 여기에 모으고, 다른 계층을 모른다.
- 5.Repository: 저장소 인터페이스의 구현(예: PlayerPrefs, 게임 서버)을 둔다. 저장 형식과 키는 이 계층 밖으로 새지 않는다.

### 참조 방향

- 번호가 작은 계층이 큰 계층을 참조한다: UI → UseCase → Manager → Domain ← Repository. 반대 방향 참조는 하지 않으며, 아래 계층이 위로 알릴 때는 `event Action`을 쓴다.
- 계층을 건너뛰는 참조는 허용한다. UI는 표시용으로 Manager를 읽고 이벤트를 구독하며, Domain 타입(값 객체, 읽기 전용 인터페이스, 열거형)을 직접 쓴다.
- 도메인 사이에는 Domain 타입만 서로 참조할 수 있다(예: 업그레이드 비용이 `Currency`). 매니저끼리는 부르지 않고, 여러 도메인을 함께 바꾸는 일은 UseCase가 맡는다.

예외:

- Manager는 저장소 구현을 직접 `new`로 만든다. 들고 있는 필드 타입은 `4.Domain`의 인터페이스로 둔다.
- 기획 값 타입과 테이블 SO는 Domain에 있지만 직렬화를 위해 `UnityEngine`(`[SerializeField]`, `ScriptableObject`)을 쓴다. 그 밖의 Domain 코드는 Unity API를 쓰지 않는다.
- 인게임 코드는 UI처럼 Manager의 공개 메서드·프로퍼티를 직접 부른다(예: 골드 더하기, 클릭 파워 읽기). Repository와 엔티티의 변경 메서드에는 손대지 않는다.

### 구성 요소

- 값 객체(4.Domain): `readonly struct`로 만들고, 생성자에서 잘못된 값(음수, NaN, 정의되지 않은 종류)을 예외로 막는다. 연산은 새 값을 돌려주며, 같음은 모든 값으로 비교한다(`IEquatable<T>`).
- 엔티티(4.Domain): 식별자(예: 종류)로 같음을 비교하는 클래스다. 상태는 자기 메서드(`TryLevelUp`처럼 성공 여부를 돌려주는 `Try…`)로만 바꾸고, 생성자에서 기획 값과 상태의 범위를 검증한다.
- 엔티티를 바깥에 내보낼 때는 읽기 전용 인터페이스(`IReadOnly…`)로 내보낸다. 변경할 수 있는 참조는 Manager만 든다.
- 저장소: 인터페이스는 `4.Domain`, 구현은 `5.Repository`에 둔다. 기획 값은 저장하지 않고 바뀌는 상태(잔액, 레벨)만 저장하며, 불러올 때 값이 없거나 깨졌으면 안전한 기본값으로 돌려준다.
- 유스케이스(2.UseCase): 상태를 들지 않는 일반 C# 클래스다. UI를 모르고, 실행 전에 `CanExecute`로 다시 확인하며, 앞 단계가 실패하면 다음 단계를 부르지 않는다.
