using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    [SerializeField] private string _playerPath = "/player";
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    // 재화 저장/불러오기

    public async UniTask LoadAsync()
    {
        ServerResponse response = await ServerAPI.Get(_playerPath);

        if (!response.IsSuccess)
        {
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }

        _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
    }

    public async UniTask SaveAsync()
    {
        string json = JsonUtility.ToJson(_data);
        ServerResponse response = await ServerAPI.Post(_playerPath, json);

        if (!response.IsSuccess)
        {
            Debug.Log($"데이터를 저장하지 못했습니다.");
        }
    }

    public void Save(Currency balance)
    {
        _data.currencies[balance.Type] = balance.Amount;

        SaveAsync().Forget();
    }

    public Currency Load(CurrencyType type)
    {
        LoadAsync();

        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    // 업그레이드 레벨 저장/불러오기
    public void Save(Upgrade upgrade)
    {
        _data.upgrades[upgrade.Type] = upgrade.Level;

        SaveAsync();
    }

    public Upgrade Load(UpgradeSpec spec)
    {
        LoadAsync();

        return new Upgrade(spec, _data.upgrades[spec.Type]);
    }
}