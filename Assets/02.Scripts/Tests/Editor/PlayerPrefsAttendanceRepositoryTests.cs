using System;
using NUnit.Framework;
using UnityEngine;

// 이메일별 출석 상태 저장·불러오기와 깨진 저장 값 처리를 확인하는 테스트.
public class PlayerPrefsAttendanceRepositoryTests
{
    private const string EmailA = "attendance-repo-test-a@example.com";
    private const string EmailB = "attendance-repo-test-b@example.com";

    private static readonly DateTime Day1 = new DateTime(2026, 12, 1);

    private static DateTime Day(int number) => Day1.AddDays(number - 1);

    [TearDown]
    public void TearDown()
    {
        // 테스트용 이메일 둘의 저장 키를 모두 지운다
        DeleteKeys(EmailA);
        DeleteKeys(EmailB);
        PlayerPrefs.Save();
    }

    private static void DeleteKeys(string email)
    {
        PlayerPrefs.DeleteKey($"{email}_Attendance_CycleStartDate");
        PlayerPrefs.DeleteKey($"{email}_Attendance_ClaimedCount");
        PlayerPrefs.DeleteKey($"{email}_Attendance_LastClaimDate");
    }

    // 깨진 값을 만들기 위해 저장소를 거치지 않고 키에 직접 쓴다
    private static void SetRaw(string email, string cycleStartDate, int claimedCount, string lastClaimDate)
    {
        PlayerPrefs.SetString($"{email}_Attendance_CycleStartDate", cycleStartDate);
        PlayerPrefs.SetInt($"{email}_Attendance_ClaimedCount", claimedCount);
        PlayerPrefs.SetString($"{email}_Attendance_LastClaimDate", lastClaimDate);
    }

    [Test]
    public void 같은_이메일로_저장하고_불러오면_세_값이_같다()
    {
        // 준비: 이메일 A로 1일 시작·3칸·마지막 수령일 6일을 저장한다.
        var repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(Day(1), 3, Day(6)));

        // 실행: 같은 이메일 A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load(Day(6));

        // 확인: 세 값이 모두 같다.
        Assert.That(loaded.CycleStartDate, Is.EqualTo(Day(1)));
        Assert.That(loaded.ClaimedCount, Is.EqualTo(3));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(Day(6)));
    }

    [Test]
    public void 다른_이메일로_저장한_상태만_있으면_새_사이클이_나온다()
    {
        // 준비: 이메일 B로만 저장한다.
        new PlayerPrefsAttendanceRepository(EmailB).Save(new Attendance(Day(1), 3, Day(6)));

        // 실행: 이메일 A로 3일에 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load(Day(3));

        // 확인: 3일에 시작하는 새 사이클이다.
        Assert.That(loaded.CycleStartDate, Is.EqualTo(Day(3)));
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 이메일마다_따로_저장되어_서로_덮어쓰지_않는다()
    {
        // 준비: 이메일 A는 3칸, 이메일 B는 1칸을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(Day(1), 3, Day(6)));
        new PlayerPrefsAttendanceRepository(EmailB).Save(new Attendance(Day(1), 1, Day(1)));

        // 실행: 각자의 이메일로 불러온다.
        Attendance loadedA = new PlayerPrefsAttendanceRepository(EmailA).Load(Day(6));
        Attendance loadedB = new PlayerPrefsAttendanceRepository(EmailB).Load(Day(6));

        // 확인: A는 3칸, B는 1칸이다.
        Assert.That(loadedA.ClaimedCount, Is.EqualTo(3));
        Assert.That(loadedB.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 아무것도_저장하지_않은_이메일로_불러오면_새_사이클이_나온다()
    {
        // 준비: 아무것도 저장하지 않은 이메일 A의 저장소를 만든다.
        var repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 3일에 불러온다.
        Attendance loaded = null;
        Assert.DoesNotThrow(() => loaded = repository.Load(Day(3)));

        // 확인: 3일 시작·0칸·마지막 수령일 null이다.
        Assert.That(loaded.CycleStartDate, Is.EqualTo(Day(3)));
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 받은_칸이_0이고_마지막_수령일이_null이면_null로_돌아온다()
    {
        // 준비: 1일 시작·0칸·마지막 수령일 null인 사이클을 저장한다.
        var repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(Day(1), 0, null));

        // 실행: 1일에 불러온다.
        Attendance loaded = repository.Load(Day(1));

        // 확인: 0칸이고 마지막 수령일은 null이다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 받은_칸이_최대_7이면_그대로_돌아온다()
    {
        // 준비: 1일 시작·7칸·마지막 수령일 7일인 사이클을 저장한다.
        var repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(Day(1), 7, Day(7)));

        // 실행: 7일에 불러온다.
        Attendance loaded = repository.Load(Day(7));

        // 확인: 7칸이고 마지막 수령일은 7일이다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(7));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(Day(7)));
    }

    [Test]
    public void 이미_끝난_사이클도_불러오기는_시작일을_그대로_돌려준다()
    {
        // 준비: 1일 시작·1칸·마지막 수령일 1일인 사이클을 저장한다.
        var repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(Day(1), 1, Day(1)));

        // 실행: 사이클이 끝난 10일에 불러온다.
        Attendance loaded = repository.Load(Day(10));

        // 확인: 사이클 시작일은 1일 그대로다.
        Assert.That(loaded.CycleStartDate, Is.EqualTo(Day(1)));
    }

    [Test]
    public void 받은_칸_수가_8이면_새_사이클이_나온다()
    {
        // 준비: 받은 칸 수를 8(최대 7 초과)로 저장해 둔다.
        SetRaw(EmailA, "2026-12-01", 8, "2026-12-07");
        var repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 5일에 불러온다.
        Attendance loaded = null;
        Assert.DoesNotThrow(() => loaded = repository.Load(Day(5)));

        // 확인: 5일 시작·0칸의 새 사이클이다.
        Assert.That(loaded.CycleStartDate, Is.EqualTo(Day(5)));
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 사이클_시작일_형식이_틀리면_새_사이클이_나온다()
    {
        // 준비: 사이클 시작일을 yyyy/MM/dd 형식으로 저장해 둔다.
        SetRaw(EmailA, "2026/12/01", 1, "2026-12-01");
        var repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 5일에 불러온다.
        Attendance loaded = null;
        Assert.DoesNotThrow(() => loaded = repository.Load(Day(5)));

        // 확인: 5일 시작·0칸의 새 사이클이다.
        Assert.That(loaded.CycleStartDate, Is.EqualTo(Day(5)));
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 받은_칸이_2인데_마지막_수령일을_읽을_수_없으면_새_사이클이_나온다()
    {
        // 준비: 받은 칸 수 2에 마지막 수령일을 abc로 저장해 둔다.
        SetRaw(EmailA, "2026-12-01", 2, "abc");
        var repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 5일에 불러온다.
        Attendance loaded = null;
        Assert.DoesNotThrow(() => loaded = repository.Load(Day(5)));

        // 확인: 5일 시작·0칸·마지막 수령일 null의 새 사이클이다.
        Assert.That(loaded.CycleStartDate, Is.EqualTo(Day(5)));
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 받은_칸이_2인데_마지막_수령일이_빈_문자열이면_새_사이클이_나온다()
    {
        // 준비: 받은 칸 수 2에 마지막 수령일을 빈 문자열로 저장해 둔다.
        SetRaw(EmailA, "2026-12-01", 2, string.Empty);
        var repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 5일에 불러온다.
        Attendance loaded = null;
        Assert.DoesNotThrow(() => loaded = repository.Load(Day(5)));

        // 확인: 5일 시작·0칸의 새 사이클이다.
        Assert.That(loaded.CycleStartDate, Is.EqualTo(Day(5)));
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 받은_칸이_0인데_마지막_수령일이_있으면_새_사이클이_나온다()
    {
        // 준비: 받은 칸 수 0에 마지막 수령일을 2026-12-03으로 저장해 둔다.
        SetRaw(EmailA, "2026-12-01", 0, "2026-12-03");
        var repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 5일에 불러온다.
        Attendance loaded = null;
        Assert.DoesNotThrow(() => loaded = repository.Load(Day(5)));

        // 확인: 5일 시작·0칸·마지막 수령일 null의 새 사이클이다.
        Assert.That(loaded.CycleStartDate, Is.EqualTo(Day(5)));
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 생성자는_이메일이_null이면_ArgumentException을_던진다()
    {
        // 실행·확인: 이메일 null로는 저장소를 만들 수 없다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(null));
    }

    [Test]
    public void 생성자는_이메일이_빈_문자열이면_ArgumentException을_던진다()
    {
        // 실행·확인: 빈 이메일로는 저장소를 만들 수 없다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(string.Empty));
    }
}
