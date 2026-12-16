using System.Collections.Generic;
using UnityEngine;

// 플레이어 데이터들(재화, 업그레이드 레벨등)을 통합 저장/로드하는 클래스
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    public void Save(Currency balance)
    {
        Debug.Log("저장");
        
        _data.currencies[balance.Type] = balance.Amount;
    }

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Upgrade upgrade)
    {
        Debug.Log("저장");

        _data.upgrades[upgrade.Type] = upgrade.Level;
    }

    public int LoadLevel(UpgradeType type)
    {
        return _data.upgrades.GetValueOrDefault(type);
    }
}