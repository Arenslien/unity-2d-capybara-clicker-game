using System;
using UnityEngine;

// 맞은 자리에서 파티클을 한 번 재생하고, 끝나면 풀로 돌아가는 이펙트
[RequireComponent(typeof(ParticleSystem))]
public class ClickEffect : MonoBehaviour
{
    private ParticleSystem _particle;
    private Action<ClickEffect> _release;

    private void Awake()
    {
        // 한 번만 재생하고, 끝나면 OnParticleSystemStopped로 알리게 한다
        _particle = GetComponent<ParticleSystem>();
        ParticleSystem.MainModule main = _particle.main;
        main.loop = false;
        main.playOnAwake = false;
        main.stopAction = ParticleSystemStopAction.Callback;
    }

    public void Initialize(Action<ClickEffect> release)
    {
        // 끝났을 때 돌아갈 곳을 기억한다
        _release = release;
    }

    public void Play(Vector2 position)
    {
        // 맞은 자리로 옮겨 처음부터 재생한다
        transform.position = position;
        _particle.Play(true);
    }

    private void OnParticleSystemStopped()
    {
        // 재생이 끝나면 풀로 돌아간다
        _release?.Invoke(this);
    }
}
