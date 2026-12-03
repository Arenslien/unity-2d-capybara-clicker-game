using UnityEngine;

// 클릭 이펙트를 풀에서 꺼내 재생하고, 끝나면 돌려받는 팩토리
public class ClickEffectFactory : PoolFactory<ClickEffect>
{
    public ClickEffect Create(Vector2 position)
    {
        // 풀에서 이펙트를 꺼내 맞은 자리에서 재생한다
        ClickEffect effect = Get();
        effect.Play(position);
        return effect;
    }

    protected override void OnCreated(ClickEffect item)
    {
        // 재생이 끝나면 이 팩토리로 돌아오게 한다
        item.Initialize(Release);
    }
}
