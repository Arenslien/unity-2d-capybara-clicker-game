// 룰렛 상태(남은 횟수, 마지막으로 돌린 날짜)를 저장하고 불러오는 저장소
public interface IRouletteRepository
{
    void Save(Roulette roulette);

    // 저장된 값이 없거나 깨졌으면 한 번도 돌리지 않은 기록을 돌려준다
    Roulette Load(int dailySpins);
}
