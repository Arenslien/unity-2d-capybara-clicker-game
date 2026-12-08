using System;

// 출석 상태를 저장하고 불러오는 저장소
public interface IAttendanceRepository
{
    void Save(Attendance attendance);

    // 저장된 값이 없거나 깨졌으면 오늘 시작하는 새 사이클을 돌려준다
    Attendance Load(DateTime today);
}
