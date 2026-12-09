using System;

// 룰렛 상태(하루 횟수, 저장된 남은 횟수, 마지막으로 돌린 날짜)를 읽기만 하는 약속. 상태는 RouletteManager.TrySpin으로만 바꾼다.
public interface IReadOnlyRoulette
{
    int DailySpins { get; }

    // 마지막으로 돌린 날짜의 남은 횟수다. 오늘 남은 횟수는 GetRemaining으로 구한다
    int RemainingSpins { get; }

    // 한 번도 돌리지 않았으면 null이다
    DateTime? LastSpinDate { get; }

    int GetRemaining(DateTime today);

    bool CanSpin(DateTime today);
}
