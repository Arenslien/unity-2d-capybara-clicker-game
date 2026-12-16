using Cysharp.Threading.Tasks;
using UnityEngine;

// 플레이어 데이터 저장소를 하나만 들고, 언제 서버에서 받고 언제 서버로 보낼지를 정하는 매니저.
// 자잘한 변경은 모았다가 주기마다 보내고, 중요한 행동이 끝나면 바로 보내고, 앱이 내려갈 때 남은 것을 보낸다.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 바뀐 값을 모아서 보내는 간격(초)
    [SerializeField] private float _autoSaveInterval = 10f;

    private PlayerDataRepository _repository;
    private float _elapsed;

    // 재화·업그레이드 매니저가 쓰는 저장소. 둘이 같은 캐시를 나눠 쓴다
    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다
        base.Awake();

        // 중복이라 지워질 인스턴스면 더 하지 않는다
        if (Instance != this)
        {
            return;
        }

        // 묶음에서 떼어 낸 뒤 씬이 바뀌어도 남긴다(DontDestroyOnLoad는 루트에만 듣는다)
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        // 저장소를 하나만 만든다
        _repository = new PlayerDataRepository();
    }

    private void Update()
    {
        // 정해진 간격이 지났고 바뀐 값이 있을 때만 보낸다
        _elapsed += Time.unscaledDeltaTime;
        if (_elapsed < _autoSaveInterval)
        {
            return;
        }

        _elapsed = 0f;
        if (_repository != null && _repository.IsDirty)
        {
            _repository.SaveAsync().Forget();
        }
    }

    // 게임 씬에 들어가기 전에 한 번 불러 기다린다. 실패하면 예외를 던진다
    public UniTask LoadAsync()
    {
        return _repository.LoadAsync();
    }

    // 업그레이드 구매처럼 중요한 행동이 끝났을 때 바로 보낸다
    public UniTask SaveNowAsync()
    {
        // 주기 저장 시계를 다시 시작하고 지금 보낸다
        _elapsed = 0f;
        return _repository.SaveAsync();
    }

    private void OnApplicationPause(bool isPaused)
    {
        // 앱이 내려가면 남은 변경을 보낸다
        if (isPaused && _repository != null && _repository.IsDirty)
        {
            _repository.SaveAsync().Forget();
        }
    }

    private void OnApplicationQuit()
    {
        // 앱을 끄면 남은 변경을 보낸다(요청이 끝나기 전에 꺼질 수 있다)
        if (_repository != null && _repository.IsDirty)
        {
            _repository.SaveAsync().Forget();
        }
    }
}
