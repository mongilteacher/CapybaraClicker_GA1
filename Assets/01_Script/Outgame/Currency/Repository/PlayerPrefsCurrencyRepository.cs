using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public void Save(CurrencyType type, double balance)
    {
        // PlayerPrefs에는 double이 없으므로 정밀도를 잃지 않게 문자열로 바꾼다
        string value = balance.ToString("R", CultureInfo.InvariantCulture);

        // 재화 종류별 키에 저장한다
        PlayerPrefs.SetString(GetKey(type), value);

        // 디스크에 바로 기록한다
        PlayerPrefs.Save();
    }

    public double Load(CurrencyType type)
    {
        // 저장된 문자열을 읽는다 (없으면 빈 문자열)
        string value = PlayerPrefs.GetString(GetKey(type), string.Empty);

        // 숫자로 바꾸지 못하면 0으로 시작한다
        if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double balance))
        {
            return 0;
        }

        return balance;
    }

    private string GetKey(CurrencyType type)
    {
        // 예: Currency_Gold
        return KeyPrefix + type;
    }
}
