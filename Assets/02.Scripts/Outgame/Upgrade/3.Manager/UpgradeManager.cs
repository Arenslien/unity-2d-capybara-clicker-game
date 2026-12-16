using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 기획 테이블로 업그레이드 다섯 종류를 만들어 들고, 종류별 조회와 레벨업, 클릭·자동 파워 계산을 맡는 매니저.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();
    private IUpgradeRepository _repository;

    // 업그레이드 레벨이 오르면 그 업그레이드를 알린다
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    // 클릭 파워 = (1 + 귤 간식) × (1 + 온천 힐링 / 100) × (1 + 황금 카피바라 / 100)
    public double ClickPower =>
        (1 + Get(UpgradeType.ClickFlat).Effect)
        * (1 + Get(UpgradeType.ClickPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 자동 파워 = (1 + 오리 친구) × (1 + 카피바라 모자 / 100) × (1 + 황금 카피바라 / 100)
    public double AutoPower =>
        (1 + Get(UpgradeType.AutoFlat).Effect)
        * (1 + Get(UpgradeType.AutoPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    protected override void Awake()
    {
        base.Awake();

        // 테이블이 비어 있으면 만들 수 없다
        if (_specTable == null)
        {
            throw new InvalidOperationException($"{nameof(UpgradeManager)}에 {nameof(UpgradeSpecTableSO)}가 연결되지 않았습니다.");
        }

        // 테이블의 줄마다 종류가 몇 번 나오는지 센다
        var counts = new Dictionary<UpgradeType, int>();
        var unknowns = new List<string>();
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            if (spec == null || !Enum.IsDefined(typeof(UpgradeType), spec.Type))
            {
                unknowns.Add(spec == null ? "null" : ((int)spec.Type).ToString());
                continue;
            }

            counts.TryGetValue(spec.Type, out int count);
            counts[spec.Type] = count + 1;
        }

        // 다섯 종류가 한 번씩 있는지 보고, 빠진 것과 겹친 것을 모은다
        var missing = new List<UpgradeType>();
        var duplicated = new List<UpgradeType>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            counts.TryGetValue(type, out int count);
            if (count == 0) missing.Add(type);
            else if (count > 1) duplicated.Add(type);
        }

        if (missing.Count > 0 || duplicated.Count > 0 || unknowns.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 테이블에는 모든 종류가 한 번씩 있어야 합니다. " +
                $"빠짐: [{string.Join(", ", missing)}], 겹침: [{string.Join(", ", duplicated)}], 알 수 없음: [{string.Join(", ", unknowns)}]");
        }

        // 로그인하지 않았거나 플레이어 데이터가 없으면 0레벨로 채워 두고 로그인 씬을 연다
        AccountManager accountManager = AccountManager.Instance;
        PlayerDataManager playerDataManager = PlayerDataManager.Instance;
        if (accountManager == null || !accountManager.IsSignedIn || playerDataManager == null)
        {
            Debug.LogWarning($"{nameof(UpgradeManager)}: 로그인한 계정이나 플레이어 데이터가 없어 {LoginSceneName}을 엽니다.");
            foreach (UpgradeSpec spec in _specTable.Specs)
            {
                _upgrades[spec.Type] = new Upgrade(spec, 0);
            }
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인할 때 서버에서 받아 둔 플레이어 데이터 저장소를 쓴다
        _repository = playerDataManager.UpgradeRepository;

        // 줄마다 저장소(캐시)에서 저장된 레벨의 업그레이드를 불러온다
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            _upgrades[spec.Type] = _repository.Load(spec);
        }
    }

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        // 종류로 업그레이드를 찾는다
        return _upgrades[type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 레벨을 올리지 못하면 알리지 않는다
        Upgrade upgrade = _upgrades[type];
        if (!upgrade.TryLevelUp()) return false;

        // 오른 레벨을 저장하고 알린다
        _repository.Save(upgrade);
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }
}
