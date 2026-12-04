---
paths:
  - "Assets/02.Scripts/Ingame/**"
---

## 인게임 구조

클릭 한 번은 `Clicker`/`AutoClicker` → `Capybara.Hit` → `CurrencyManager`(골드) + `FeedbackContainer`(연출) 순서로 흐른다.

- 때리기
  - `Clicker`(`--- Click ---`의 Clicker 오브젝트): `Pointer.current`의 누름을 뗀 프레임에 화면 좌표를 월드 좌표로 바꾸고, `Physics2D.OverlapPoint`로 `Capybara`를 찾아 `UpgradeManager.Instance.ClickPower`로 때린다. `ClickType.Manual`.
  - `AutoClicker`(씬의 Duck 인스턴스): `_interval`마다 카피바라 위치를 `UpgradeManager.Instance.AutoPower`로 때린다. `ClickType.Auto`.
- `Capybara.Hit(damage, hitPosition, clickType)`: `CurrencyManager.Instance.Add`로 대미지만큼 골드를 더하고, `ClickInfo`(읽기 전용 구조체: `Damage`, `HitPosition`, `ClickType`)를 만들어 `FeedbackContainer.PlayAllFeedback`에 넘긴다.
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
- 골드와 클릭·자동 파워는 아웃게임 매니저가 맡는다. 인게임은 매니저의 공개 메서드·프로퍼티만 부르고, 그 구조는 `.claude/rules/outgame.md`를 따른다.
