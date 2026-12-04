using System;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 매니저의 역할은 재화 데이터들을 관리(BREAD)

    private readonly double[] _balances = new double[(int)CurrencyType.Count];

    public double Get(CurrencyType type) => _balances[(int)type];


    // 골드나 젬이 바뀌면 알린다 (매니저는 누가 듣는지 모른다)
    public event Action OnCurrencyChanged;

    public void Add(CurrencyType type, double amount)
    {
        // 음수는 받지 않는다
        if (amount <= 0)
        {
            return;
        }

        // 재화를 늘린다
        _balances[(int)type] += amount;

        // 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpend(CurrencyType type, double amount)
    {
        // 음수이거나 골드가 모자라면 쓰지 않는다
        if (amount < 0 || Get(type) < amount)
        {
            return false;
        }

        // 재화를 줄인다
        _balances[(int)type] -= amount;

        // 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}