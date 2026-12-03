using UnityEngine;

// 카피바라를 직접 클릭한 자리에 파티클 이펙트를 터뜨리는 피드백
public class ClickParticleFeedback : MonoBehaviour, IFeedback
{
    [Header("이펙트 팩토리")]
    [SerializeField] private ClickEffectFactory _effectFactory;

    private void Awake()
    {
        // 팩토리 칸이 비어 있으면 알린다
        if (_effectFactory == null)
        {
            Debug.LogError("ClickParticleFeedback: Effect Factory 칸이 비어 있습니다. ClickEffectFactory를 연결하세요.", this);
        }
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 수동 클릭일 때만 재생한다
        if (clickInfo.ClickType != ClickType.Manual) return;

        // 팩토리에서 이펙트를 받아 맞은 자리에서 재생한다
        _effectFactory.Create(clickInfo.HitPosition);
    }
}
