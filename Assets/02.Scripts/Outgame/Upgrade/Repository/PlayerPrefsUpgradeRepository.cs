using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    public void Save(Upgrade upgrade)
    {
        // 기획 값은 테이블에 있으므로 종류별 레벨만 저장한다
        PlayerPrefs.SetInt(KeyPrefix + upgrade.Type, upgrade.Level);
        PlayerPrefs.Save();
    }

    public Upgrade Load(UpgradeSpec spec)
    {
        // 저장된 레벨을 읽고, 없으면 0으로 본다
        int level = PlayerPrefs.GetInt(KeyPrefix + spec.Type, 0);

        // 저장된 레벨이 지금 기획의 범위를 벗어나면 0부터 최대 레벨 사이로 맞춘다
        level = Mathf.Clamp(level, 0, spec.MaxLevel);
        return new Upgrade(spec, level);
    }
}
