using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    public void Save(Upgrade upgrade)
    {
        // 업그레이드 종류별 키에 레벨을 저장한다
        PlayerPrefs.SetInt(GetKey(upgrade.Type), upgrade.Level);

        // 디스크에 바로 기록한다
        PlayerPrefs.Save();
    }

    public int LoadLevel(UpgradeType type)
    {
        // 저장된 레벨을 읽는다 (없으면 0). 범위 보정은 호출하는 쪽이 한다
        return PlayerPrefs.GetInt(GetKey(type), 0);
    }

    private string GetKey(UpgradeType type)
    {
        // 예: Upgrade_ClickFlat
        return KeyPrefix + type;
    }
}
