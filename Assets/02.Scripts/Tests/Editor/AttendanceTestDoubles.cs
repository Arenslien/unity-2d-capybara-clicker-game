using System;
using System.Collections.Generic;

// 매니저·유스케이스 테스트가 함께 쓰는 가짜 시계.
public class FakeClock : IClock
{
    public DateTime UtcNow { get; set; }

    public FakeClock(DateTime utcNow)
    {
        UtcNow = utcNow;
    }
}

// 매니저·유스케이스 테스트가 함께 쓰는 가짜 저장소. 불러올 상태를 테스트가 정하고, 저장 호출을 기록한다.
public class FakeAttendanceRepository : IAttendanceRepository
{
    private readonly Attendance _loaded;

    // Load가 마지막으로 받은 오늘 날짜
    public DateTime? LoadedToday { get; private set; }

    // Save가 불린 순간의 값(매니저가 들고 있는 엔티티는 나중에 바뀌므로 복사해 둔다)
    public List<(DateTime CycleStartDate, int ClaimedCount, DateTime? LastClaimDate)> Saved { get; } =
        new List<(DateTime, int, DateTime?)>();

    public int SaveCount => Saved.Count;

    public FakeAttendanceRepository(Attendance loaded)
    {
        _loaded = loaded;
    }

    public Attendance Load(DateTime today)
    {
        // 받은 날짜를 기록하고 테스트가 정한 상태를 돌려준다
        LoadedToday = today;
        return _loaded;
    }

    public void Save(Attendance attendance)
    {
        // 호출 순간의 세 값을 복사해 기록한다
        Saved.Add((attendance.CycleStartDate, attendance.ClaimedCount, attendance.LastClaimDate));
    }
}
