using System;

// UTC 시각을 한국 시간(KST, UTC+9) 날짜로 바꾸고, 다음 KST 자정을 계산하는 달력.
public static class KstCalendar
{
    private static readonly TimeSpan Offset = TimeSpan.FromHours(9);

    public static DateTime ToDate(DateTime utcNow)
    {
        // UTC에 9시간을 더한 뒤 날짜만 남긴다
        return (utcNow + Offset).Date;
    }

    public static TimeSpan UntilNextMidnight(DateTime utcNow)
    {
        // KST 기준 지금 시각과 다음 날 0시의 차이를 구한다
        DateTime kstNow = utcNow + Offset;
        return kstNow.Date.AddDays(1) - kstNow;
    }
}
