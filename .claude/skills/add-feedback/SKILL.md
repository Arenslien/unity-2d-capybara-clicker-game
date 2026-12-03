---
name: add-feedback
description: 카피바라를 때릴 때 재생되는 새 피드백 컴포넌트(IFeedback 구현체)를 Assets/02.Scripts/Ingame/Feedback/에 추가한다. "피드백 추가", "타격 시 화면 흔들기", "대미지 숫자 띄우기", "맞을 때 연출 넣기"처럼 타격 연출을 새로 만들 때 쓴다.
---

# 피드백 추가

카피바라가 맞으면 `Capybara.Hit`가 `ClickInfo`를 만들어 `FeedbackContainer.PlayAllFeedback`에 넘긴다. `FeedbackContainer`는 Awake에서 자기와 자식에 붙은 `IFeedback`을 모두 모아 두었다가 차례로 `PlayFeedback(clickInfo)`를 부른다. 그래서 새 연출은 `IFeedback`을 구현한 컴포넌트 하나를 만들어 붙이기만 하면 된다.

## 먼저 읽을 것

- `CLAUDE.md`: 범위(만들지 않는 것), 코드 규칙, UI 규칙
- `Assets/02.Scripts/Ingame/Feedback/IFeedback.cs`: `PlayFeedback`의 현재 매개변수
- `Assets/02.Scripts/Ingame/Feedback/FeedbackContainer.cs`: 피드백을 찾는 방법(어느 오브젝트에 붙여야 하는지)
- `Assets/02.Scripts/Ingame/Click/ClickInfo.cs`: 넘어오는 값(`Damage`, `HitPosition`, `ClickType`)
- 같은 폴더의 기존 피드백(`ScaleFeedback`, `FlashFeedback`, `SoundFeedback`): 필드 배치와 Tween을 다루는 방식

## 작업 순서

1. **확인한다.** `PlayFeedback`의 매개변수와 `ClickInfo`의 값을 확인하고, 새 연출에 필요한 참조(컴포넌트, 프리팹, 카메라 등)와 조절값(세기, 시간 등)을 정리한다.
2. **바꿔야 할 기존 파일이 있으면 멈춘다.** `Capybara`, `FeedbackContainer`, `IFeedback`, `ClickInfo`, `GameManager`나 기존 피드백을 고쳐야만 만들 수 있으면 **파일을 만들기 전에 멈추고** 무엇을 왜 바꿔야 하는지 사용자에게 알린다. 예: `ClickInfo`에 없는 값이 필요하다, 연출 순서를 바꿔야 한다, 기존 피드백과 같은 대상을 건드린다.
3. **파일 하나만 만든다.** `Assets/02.Scripts/Ingame/Feedback/<이름>Feedback.cs` 하나만 만든다. `.meta`는 Unity가 만든다.
4. **검사한다.**
   - 서식: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`
   - 컴파일: `unity status --project-path .`로 Editor 연결을 확인한다. 연결돼 있으면 `unity recompile --project-path .`를 돌리고 `unity command console get --level error`로 Console 오류를 본다. 연결이 없으면 **컴파일 미확인**으로 보고한다.

## 구현 규칙

- `PlayFeedback`은 연출만 한다. 골드나 게임 데이터를 바꾸지 않는다. 다른 피드백, `Capybara`, `GameManager`를 참조하지 않는다. 필요한 값은 `ClickInfo`에서 읽는다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 둔다. `[Header("...")]`로 묶는다.
- 고정된 참조(`GetComponent`, `Camera.main` 등)는 `Awake`에서 한 번 찾아 필드에 담는다. `PlayFeedback` 안에서 매번 찾지 않는다.
- 같은 대상에 Tween을 다시 시작할 때는 `DOKill()`로 이전 Tween을 끊는다. 그 뒤 기준값으로 되돌린 다음 시작한다. 기준값(원래 색, 위치 등)은 `Awake`에서 저장해 둔다. 이렇게 해야 연타해도 값이 밀리지 않는다.
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다. `Awake`에서 `Debug.LogError("...", this)`로 어느 칸이 비었는지 알린다. `PlayFeedback`에 `if (x == null) return;` 같은 조용한 건너뛰기를 넣지 않는다.
- 씬과 프리팹은 건드리지 않는다. 프리팹이 필요하면 `[SerializeField]` 칸으로 받고, 연결은 사용자에게 맡긴다. 제공 에셋 팩의 프리팹을 쓴다(예: 대미지 숫자는 `02_Prefab/Ingame/DamageFloater`). 코드로 UI나 오브젝트를 새로 조립하지 않는다.
- CLAUDE.md의 "만들지 않는 것"(오브젝트 풀링 등)은 넣지 않는다.
- CLAUDE.md 코드 규칙을 지킨다: 클래스 위 한 줄 주석, 메서드 안 단계별 한국어 주석, `private` 명시, 중괄호는 새 줄, 함수 분리는 1~2단계까지.

## 뼈대

```csharp
using DG.Tweening;
using UnityEngine;

// <무엇을 하는 피드백인지 한 줄>
public class <이름>Feedback : MonoBehaviour, IFeedback
{
    [Header("<연출 이름>")]
    [SerializeField] private float _duration = 0.2f;

    private Transform _target;
    private Vector3 _originalValue;

    private void Awake()
    {
        // 고정된 참조를 한 번 찾고 기준값을 저장한다
        _target = transform;
        _originalValue = _target.localPosition;
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 이전 Tween을 끊고 기준값으로 되돌린다
        _target.DOKill();
        _target.localPosition = _originalValue;

        // 연출을 시작한다
        // ...
    }
}
```

## 보고할 것

- 새 파일 경로, 기존 파일을 바꿨는지 여부(바꾸지 않았어야 한다)
- 서식 검사 결과, Unity 컴파일·Console 확인 여부(미확인이면 그렇다고 적는다)
- 사용자가 Editor에서 할 일
  - **붙일 오브젝트**: `FeedbackContainer`가 붙은 오브젝트나 그 자식이어야 한다(보통 Capybara의 자식 Visual). 비활성 오브젝트에 붙이면 찾지 못한다.
  - **연결할 칸**: 비어 있으면 안 되는 Inspector 칸과 넣을 에셋
  - **Play에서 볼 동작**: 카피바라를 클릭할 때, 그리고 오리가 자동 공격할 때 무엇이 보이고 들려야 하는지
