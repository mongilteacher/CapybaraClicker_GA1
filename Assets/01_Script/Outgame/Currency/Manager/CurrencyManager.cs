using System;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 매니저의 역할은 재화 데이터들을 관리(BREAD)
    // B: Browse
    // R: Read
    // E: Edit
    // A: Add
    // D: Delete

    private readonly double[] _balances = new double[(int)CurrencyType.Count];

    // 잔액을 저장하고 불러오는 저장소 (어디에 저장하는지는 몰라도 된다)
    private ICurrencyRepository _repository;

    public double Get(CurrencyType type) => _balances[(int)type];


    // 골드나 젬이 바뀌면 알린다 (매니저는 누가 듣는지 모른다)
    public event Action OnCurrencyChanged;

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 파괴될 객체라면 더 진행하지 않는다
        if (Instance != this)
        {
            return;
        }

        // PlayerPrefs 저장소를 사용한다
        _repository = new PlayerPrefsCurrencyRepository();

        // 저장된 잔액을 재화마다 불러온다
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    public void Add(CurrencyType type, double amount)
    {
        // 음수는 받지 않는다
        if (amount <= 0)
        {
            return;
        }

        // 재화를 늘린다
        _balances[(int)type] += amount;

        // 바뀐 잔액을 저장한다
        _repository.Save(type, _balances[(int)type]);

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

        // 바뀐 잔액을 저장한다
        _repository.Save(type, _balances[(int)type]);

        // 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}