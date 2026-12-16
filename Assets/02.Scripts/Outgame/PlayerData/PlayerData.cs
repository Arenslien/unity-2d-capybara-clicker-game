using System.Collections.Generic;
using Newtonsoft.Json;

// 서버와 주고받는 플레이어 데이터 한 덩어리. 재화와 업그레이드 레벨을 함께 담는다.
public class PlayerData
{
    // 재화 종류별 잔액. JSON 키는 서버와 맞춰 소문자로 쓴다.
    [JsonProperty("currencies")]
    public Dictionary<CurrencyType, double> Currencies { get; set; } = new Dictionary<CurrencyType, double>();

    // 업그레이드 종류별 레벨
    [JsonProperty("upgrades")]
    public Dictionary<UpgradeType, int> Upgrades { get; set; } = new Dictionary<UpgradeType, int>();
}
