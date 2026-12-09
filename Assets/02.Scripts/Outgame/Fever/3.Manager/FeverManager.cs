using System;
using UnityEngine;

// 피버 상태(Fever)를 유일하게 들고, 게이지 충전을 받고 게임 시간을 흘려보내며 바뀐 것을 알리는 매니저.
[DefaultExecutionOrder(-100)]
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _spec;

    private Fever _fever;

    // 피버 게이지가 바뀌면 알린다
    public event Action OnFeverGaugeChanged;

    // 충전으로 피버가 켜지면 알린다
    public event Action OnFeverStarted;

    // 시간이 다 지나 피버가 끝나면 알린다
    public event Action OnFeverEnded;

    public IReadOnlyFever Fever => _fever;

    // 피버 중이면 기획 배율, 아니면 1이다
    public double DamageMultiplier => _fever.DamageMultiplier;

    protected override void Awake()
    {
        base.Awake();

        // 기획 값 에셋이 없으면 만들 수 없다
        if (_spec == null)
        {
            throw new InvalidOperationException($"{nameof(FeverManager)}에 {nameof(FeverSpecSO)}가 연결되지 않았습니다.");
        }

        // 저장하지 않으므로 항상 클릭 0, 꺼진 피버로 시작한다(기획 값 검사는 Fever 생성자가 한다)
        _fever = new Fever(_spec.Spec);
    }

    private void Update()
    {
        // 게임 시간을 흘려보내고, 이번 프레임에 피버가 끝났으면 알린다
        if (_fever.Tick(Time.deltaTime))
        {
            OnFeverEnded?.Invoke();
        }
    }

    public bool TryCharge()
    {
        // 채우지 못하면(피버 중) 알리지 않는다
        if (!_fever.TryCharge()) return false;

        // 게이지가 바뀐 것을 알린다
        OnFeverGaugeChanged?.Invoke();

        // 이번 충전으로 피버가 켜졌으면 이어서 알린다
        if (_fever.IsActive)
        {
            OnFeverStarted?.Invoke();
        }

        return true;
    }
}
