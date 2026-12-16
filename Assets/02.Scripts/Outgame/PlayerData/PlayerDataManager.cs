using UnityEngine;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void Awake()
    {
        base.Awake();
        _repository = new PlayerDataRepository();

        DontDestroyOnLoad(gameObject);
    }
}