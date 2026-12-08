using System;

// 기기 시계로 지금 시각(UTC)을 알려 주는 시계. 서버 시간을 도입하면 서버 시계 구현으로 바꾼다.
public class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
