// 돌리기 한 번의 결과(뽑힌 칸 번호와 지급할 보상)를 담는 값.
public readonly struct RouletteSpinResult
{
    public int SlotIndex { get; }

    public Currency Reward { get; }

    public RouletteSpinResult(int slotIndex, Currency reward)
    {
        // 칸 번호와 보상을 그대로 담는다
        SlotIndex = slotIndex;
        Reward = reward;
    }
}
