using UnityEngine;

// 일정 간격마다 카피바라 자동으로 공격(클릭)
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        // 간격마다 자동 공격을 시도한다
        TryAutoAttack();
    }

    // 웬만하면 함수마다 조기 리턴을 구현해야 한다.
    // 시간을 쌓다가 간격이 지나면 카피바라를 한 번 때린다
    private void TryAutoAttack()
    {
        // 카피바라가 없으면 공격하지 않는다
        if (_capybara == null) return;

        // 흐른 시간을 쌓는다
        _elapsed += Time.deltaTime;

        // 간격이 아직 안 됐으면 기다린다
        if (_elapsed < _interval) return;

        // 타이머를 초기화하고 공격한다
        _elapsed = 0f;
        _capybara.Hit(UpgradeManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto);
    }
}