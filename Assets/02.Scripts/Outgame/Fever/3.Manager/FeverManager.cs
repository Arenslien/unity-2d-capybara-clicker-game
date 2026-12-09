using System;
using UnityEngine;

// 피버 상태(Fever)를 유일하게 들고, 게이지 충전을 받고 게임 시간을 흘려보내며 바뀐 것을 알리는 매니저.
[DefaultExecutionOrder(-100)]
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _spec;

    // 피버 게이지가 바뀌면 알린다
    public event Action OnFeverGaugeChanged;

    // 충전으로 피버가 켜지면 알린다
    public event Action OnFeverStarted;

    // 시간이 다 지나 피버가 끝나면 알린다
    public event Action OnFeverEnded;

    public IReadOnlyFever Fever => throw new NotImplementedException();

    public double DamageMultiplier => throw new NotImplementedException();

    protected override void Awake()
    {
        base.Awake();
        throw new NotImplementedException();
    }

    private void Update()
    {
        throw new NotImplementedException();
    }

    public bool TryCharge()
    {
        throw new NotImplementedException();
    }
}
