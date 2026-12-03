using UnityEngine;

// 맞은 자리 근처에 대미지 숫자 플로터를 띄우는 피드백
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("플로터")]
    [SerializeField] private DamageFloater _floaterPrefab;

    [Header("랜덤 오프셋 (± 범위)")]
    [SerializeField] private Vector2 _randomOffset = new Vector2(0.4f, 0.2f);

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 알린다
        if (_floaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: Floater Prefab 칸이 비어 있습니다. DamageFloater 프리팹을 연결하세요.", this);
        }
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 맞은 자리에 랜덤 오프셋을 더한다
        Vector2 offset = new Vector2(
            Random.Range(-_randomOffset.x, _randomOffset.x),
            Random.Range(-_randomOffset.y, _randomOffset.y));
        ClickInfo floaterInfo = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 플로터를 만들어 대미지를 띄운다
        DamageFloater floater = Instantiate(_floaterPrefab, floaterInfo.HitPosition, Quaternion.identity);
        floater.Show(floaterInfo);
    }
}
