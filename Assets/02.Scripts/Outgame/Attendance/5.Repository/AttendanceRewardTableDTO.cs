using System;
using System.Collections.Generic;

// 게임 서버가 돌려주는 출석 보상 한 줄. 필드 이름은 서버 JSON 키와 같아야 한다.
[Serializable]
public class AttendanceRewardDTO
{
    public int day;
    public string type;
    public int amount;
}

// 게임 서버가 돌려주는 출석 보상 테이블({"rewards":[...]}).
[Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceRewardDTO> rewards;
}
