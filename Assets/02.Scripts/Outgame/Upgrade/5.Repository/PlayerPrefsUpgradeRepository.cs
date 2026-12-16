using System;
using UnityEngine;

// 계정 이메일별로 업그레이드 레벨을 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    // 모든 키 앞에 붙는 계정 구분자. 예: {이메일}_Upgrade_ClickFlat
    private readonly string _accountPrefix;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 없으면 계정을 구분할 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소에는 로그인한 이메일이 필요합니다.", nameof(email));
        }

        // 이메일 뒤에 구분 문자를 붙여 키 앞부분으로 쓴다
        _accountPrefix = email + "_";
    }

    public void Save(Upgrade upgrade)
    {
        // 기획 값은 테이블에 있으므로 종류별 레벨만 저장한다
        PlayerPrefs.SetInt(GetKey(upgrade.Type), upgrade.Level);
        PlayerPrefs.Save();
    }

    public Upgrade Load(UpgradeSpec spec)
    {
        Debug.Log("업그레이드 데이터 로드 중...");
        // 저장된 레벨을 읽고, 없으면 0으로 본다
        int level = PlayerPrefs.GetInt(GetKey(spec.Type), 0);

        // 저장된 레벨이 지금 기획의 범위를 벗어나면 0부터 최대 레벨 사이로 맞춘다
        level = Mathf.Clamp(level, 0, spec.MaxLevel);
        return new Upgrade(spec, level);
    }

    // 계정과 업그레이드 종류로 저장 키를 만든다
    private string GetKey(UpgradeType type) => _accountPrefix + KeyPrefix + type;
}