using UnityEngine;

// 카피바라를 직접 클릭한 자리에 파티클 이펙트를 터뜨리는 피드백
public class ClickParticleFeedback : MonoBehaviour, IFeedback
{
    [Header("파티클")]
    [SerializeField] private ParticleSystem _particlePrefab;

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 알린다
        if (_particlePrefab == null)
        {
            Debug.LogError("ClickParticleFeedback: Particle Prefab 칸이 비어 있습니다. 파티클 프리팹을 연결하세요.", this);
        }
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 수동 클릭일 때만 재생한다
        if (clickInfo.ClickType != ClickType.Manual) return;

        // 맞은 자리에 파티클을 만든다
        ParticleSystem particle = Instantiate(_particlePrefab, clickInfo.HitPosition, Quaternion.identity);

        // 한 번만 재생하고, 끝나면 스스로 지워지게 한다
        ParticleSystem.MainModule main = particle.main;
        main.loop = false;
        main.stopAction = ParticleSystemStopAction.Destroy;
        particle.Play();
    }
}
