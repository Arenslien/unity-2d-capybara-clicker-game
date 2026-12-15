using System.Collections.Generic;
using System.Threading.Tasks;

// 출석 보상 테이블(기획 값)을 바깥에서 불러오는 곳
public interface IAttendanceRewardTableSource
{
    // 불러오지 못했거나 형식이 틀렸으면 null을 돌려준다(값의 검사는 AttendanceRewards가 맡는다)
    Task<IReadOnlyList<AttendanceRewardSpec>> Load();
}
