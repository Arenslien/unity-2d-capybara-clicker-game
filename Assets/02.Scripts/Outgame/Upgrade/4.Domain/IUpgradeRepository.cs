// 업그레이드 레벨을 저장하고 불러오는 저장소
public interface IUpgradeRepository
{
    void Save(Upgrade upgrade);
    Upgrade Load(UpgradeSpec spec);
}
