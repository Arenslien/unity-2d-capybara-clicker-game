using System;

// 재화 관리를 위한 - CRUDS
// - C: Create  : CurrencyType에서 관리
// - R: Read    : Get 프로퍼티
// - U: Update  : Add & TrySpend
// - D: Delete  : CurrencyType에서 관리
// - S: Search  :

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];
    private readonly ICurrencyRepository _repository = new PlayerPrefsCurrencyRepository();

    public Currency Get(CurrencyType type) => _balances[(int)type];

    // 골드나 젬이 바뀌면 알린다
    public event Action OnCurrencyChanged;

    protected override void Awake()
    {
        base.Awake();

        // 저장소에서 모든 재화 잔액을 불러온다
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    public void Add(Currency amount)
    {
        // 같은 종류의 잔액에 더하고 저장한 뒤 알린다
        int index = (int)amount.Type;
        _balances[index] += amount;
        _repository.Save(_balances[index]);
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpend(Currency cost)
    {
        // 부족하면 쓰지 않는다
        int index = (int)cost.Type;
        if (_balances[index] < cost) return false;

        // 빼고 저장한 뒤 알린다
        _balances[index] -= cost;
        _repository.Save(_balances[index]);
        OnCurrencyChanged?.Invoke();
        return true;
    }
}