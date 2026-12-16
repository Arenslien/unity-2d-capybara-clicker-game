using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 플레이어 데이터를 메모리에 한 덩어리로 들고, 서버(/player)와 통째로 주고받는 저장소.
// Save·Load는 메모리(캐시)만 읽고 쓰며, 서버와의 통신은 LoadAsync·SaveAsync에서만 한다.
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private const string PlayerPath = "/player";

    // 서버에서 받아 둔 플레이어 데이터(캐시)
    private PlayerData _data = new PlayerData();

    // 마지막으로 보낸 뒤 캐시가 바뀌었는지
    public bool IsDirty { get; private set; }

    public async UniTask LoadAsync()
    {
        // 서버에서 플레이어 데이터를 통째로 받는다
        ServerResponse response = await ServerAPI.Get(PlayerPath);
        if (!response.IsSuccess)
        {
            throw new Exception($"플레이어 데이터를 불러오지 못했습니다. (상태 코드: {response.StatusCode})");
        }

        // 받은 JSON을 캐시로 바꾸고, 비어 있는 부분은 빈 값으로 채운다
        PlayerData loaded = JsonConvert.DeserializeObject<PlayerData>(response.Body) ?? new PlayerData();
        loaded.Currencies ??= new Dictionary<CurrencyType, double>();
        loaded.Upgrades ??= new Dictionary<UpgradeType, int>();
        _data = loaded;

        // 방금 받은 값이므로 보낼 것이 없다
        IsDirty = false;
    }

    public async UniTask SaveAsync()
    {
        // 보내기 전에 표시를 지운다. 보내는 동안 바뀐 값은 다시 표시된다
        IsDirty = false;

        // 받을 때와 같은 Newtonsoft로 캐시 전체를 JSON으로 만들어 보낸다
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerAPI.Post(PlayerPath, json);

        // 실패하면 다음에 다시 보내도록 표시를 되살린다
        if (!response.IsSuccess)
        {
            IsDirty = true;
            Debug.LogWarning($"플레이어 데이터를 저장하지 못했습니다. (상태 코드: {response.StatusCode})");
        }
    }

    public void Save(Currency balance)
    {
        // 캐시의 잔액만 바꾸고 보낼 것이 있다고 표시한다
        _data.Currencies[balance.Type] = balance.Amount;
        IsDirty = true;
    }

    public Currency Load(CurrencyType type)
    {
        // 캐시에서 잔액을 읽고, 없거나 쓸 수 없는 값이면 0으로 본다
        double amount = _data.Currencies.GetValueOrDefault(type);
        if (double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0)
        {
            amount = 0;
        }

        return new Currency(type, amount);
    }

    public void Save(Upgrade upgrade)
    {
        // 캐시의 레벨만 바꾸고 보낼 것이 있다고 표시한다
        _data.Upgrades[upgrade.Type] = upgrade.Level;
        IsDirty = true;
    }

    public Upgrade Load(UpgradeSpec spec)
    {
        // 캐시에서 레벨을 읽고, 없으면 0으로 본다
        int level = _data.Upgrades.GetValueOrDefault(spec.Type);

        // 지금 기획의 범위를 벗어나면 0부터 최대 레벨 사이로 맞춘다
        level = Mathf.Clamp(level, 0, spec.MaxLevel);
        return new Upgrade(spec, level);
    }
}
