using System;

// 룰렛 돌리기 한 번을 CanExecute → RouletteManager.TrySpin → CurrencyManager.Add 순서로 묶는 유스케이스.
public class SpinRouletteUseCase
{
    private readonly RouletteManager _roulette;
    private readonly Action<Currency> _addCurrency;

    public SpinRouletteUseCase(RouletteManager roulette, Action<Currency> addCurrency)
    {
        // 룰렛 매니저와 재화 더하기가 없으면 만들 수 없다
        _roulette = roulette ?? throw new ArgumentNullException(nameof(roulette));
        _addCurrency = addCurrency ?? throw new ArgumentNullException(nameof(addCurrency));
    }

    public SpinRouletteUseCase()
        : this(RouletteManager.Instance, amount => CurrencyManager.Instance.Add(amount))
    {
    }

    public bool CanExecute()
    {
        // 오늘 돌릴 수 있는지 매니저에게 묻는다
        return _roulette.CanSpinToday;
    }

    public bool Execute(out RouletteSpinResult result)
    {
        // 돌릴 수 없으면 아무것도 하지 않는다
        result = default;
        if (!CanExecute()) return false;

        // 돌리기를 먼저 기록하고, 실패하면 재화를 더하지 않는다
        if (!_roulette.TrySpin(out result)) return false;

        // 뽑힌 칸의 보상을 재화에 더한다
        _addCurrency(result.Reward);
        return true;
    }
}
