using System.Collections.Generic;
using UnityEngine;

// 룰렛 6칸(RouletteSlotSpec)과 하루 횟수, 회전 시간을 담는 기획 값 에셋.
[CreateAssetMenu(fileName = "RouletteTable", menuName = "Capybara Clicker/Roulette Table")]
public class RouletteTableSO : ScriptableObject
{
    [SerializeField] private List<RouletteSlotSpec> _slots = new List<RouletteSlotSpec>();
    [SerializeField] private int _dailySpins = RouletteDraw.DefaultDailySpins;
    [SerializeField] private float _spinDurationSeconds = RouletteDraw.DefaultSpinDurationSeconds;

    public IReadOnlyList<RouletteSlotSpec> Slots => _slots;

    public int DailySpins => _dailySpins;

    public float SpinDurationSeconds => _spinDurationSeconds;
}
