// 재화 잔액을 저장하고 불러오는 저장소
public interface ICurrencyRepository
{
    void Save(Currency balance);
    Currency Load(CurrencyType type);
}
