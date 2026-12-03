using UnityEngine;

// 대미지 플로터를 풀에서 꺼내 띄우고, 다 뜨면 돌려받는 팩토리
public class DamageFloaterFactory : PoolFactory<DamageFloater>
{
    public DamageFloater Create(ClickInfo clickInfo)
    {
        // 풀에서 플로터를 꺼내 대미지를 띄운다
        DamageFloater floater = Get();
        floater.Show(clickInfo);
        return floater;
    }

    protected override void OnCreated(DamageFloater item)
    {
        // 다 뜨면 이 팩토리로 돌아오게 한다
        item.Initialize(Release);
    }
}
