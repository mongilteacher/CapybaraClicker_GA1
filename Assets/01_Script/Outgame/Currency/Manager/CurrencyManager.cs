using System;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private double _gold;
    private double _gem;

    public double Gold => _gold;
    public double Gem => _gem;

    // 골드나 젬이 바뀌면 알린다 (매니저는 누가 듣는지 모른다)
    public event Action OnCurrencyChanged;

    public void AddGold(double amount)
    {
        // 음수는 받지 않는다
        if (amount <= 0)
        {
            return;
        }

        // 골드를 늘린다
        _gold += amount;

        // 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpendGold(double amount)
    {
        // 음수이거나 골드가 모자라면 쓰지 않는다
        if (amount < 0 || _gold < amount)
        {
            return false;
        }

        // 골드를 줄인다
        _gold -= amount;

        // 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }

    public void AddGem(double amount)
    {
        // 음수는 받지 않는다
        if (amount <= 0)
        {
            return;
        }

        // 젬을 늘린다
        _gem += amount;

        // 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpendGem(double amount)
    {
        // 음수이거나 젬이 모자라면 쓰지 않는다
        if (amount < 0 || _gem < amount)
        {
            return false;
        }

        // 젬을 줄인다
        _gem -= amount;

        // 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}