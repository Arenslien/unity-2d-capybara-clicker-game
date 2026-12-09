using System;

// 지금 시각(UTC)을 알려 주는 시계. 기기 시계와 서버 시계를 바꿔 끼울 수 있게 한다.
public interface IClock
{
    DateTime UtcNow { get; }
}
