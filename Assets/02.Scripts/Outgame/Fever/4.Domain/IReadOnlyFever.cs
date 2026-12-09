// 피버 상태(채운 클릭 수, 게이지, 켜짐 여부, 대미지 배율)를 읽기만 하는 약속. 게이지는 FeverManager.TryCharge로만 채운다.
public interface IReadOnlyFever
{
    int ChargedClicks { get; }

    int RequiredClicks { get; }

    // 채운 클릭 수 / 필요 클릭 수(0~1)
    float GaugeRatio { get; }

    // 채운 클릭 수 * 100 / 필요 클릭 수(내림)
    int GaugePercent { get; }

    bool IsActive { get; }

    double DamageMultiplier { get; }
}
