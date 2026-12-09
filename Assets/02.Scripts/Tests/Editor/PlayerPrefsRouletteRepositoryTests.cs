using System;
using NUnit.Framework;
using UnityEngine;

// 이메일별 룰렛 상태 저장·불러오기와 없거나 깨진 저장 값 처리를 확인하는 테스트.
public class PlayerPrefsRouletteRepositoryTests
{
    private const string EmailA = "roulette-repo-test-a@example.com";
    private const string EmailB = "roulette-repo-test-b@example.com";

    private static readonly DateTime Today = new DateTime(2026, 12, 9);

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
        PlayerPrefs.DeleteKey($"{email}_Roulette_RemainingSpins");
        PlayerPrefs.DeleteKey($"{email}_Roulette_LastSpinDate");
    }

    // 깨진 값을 만들기 위해 저장소를 거치지 않고 키에 직접 쓴다
    private static void SetRaw(string email, int remainingSpins, string lastSpinDate)
    {
        PlayerPrefs.SetInt($"{email}_Roulette_RemainingSpins", remainingSpins);
        PlayerPrefs.SetString($"{email}_Roulette_LastSpinDate", lastSpinDate);
    }

    private static void AssertEmpty(Roulette roulette)
    {
        Assert.That(roulette.RemainingSpins, Is.EqualTo(3));
        Assert.That(roulette.LastSpinDate, Is.Null);
    }

    [Test]
    public void 같은_이메일로_저장하고_불러오면_두_값이_같다()
    {
        // 준비: 오늘 1번 남은 기록을 저장한다.
        var repository = new PlayerPrefsRouletteRepository(EmailA);
        repository.Save(new Roulette(3, 1, Today));

        // 실행: 새 저장소로 불러온다.
        Roulette loaded = new PlayerPrefsRouletteRepository(EmailA).Load(3);

        // 확인: 남은 횟수와 날짜가 같다.
        Assert.That(loaded.RemainingSpins, Is.EqualTo(1));
        Assert.That(loaded.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 계정_A와_B는_따로_저장된다()
    {
        // 준비: A만 0번 남은 기록을 저장한다.
        new PlayerPrefsRouletteRepository(EmailA).Save(new Roulette(3, 0, Today));

        // 실행: B로 불러온다.
        Roulette loaded = new PlayerPrefsRouletteRepository(EmailB).Load(3);

        // 확인: B는 기록 없음이다.
        AssertEmpty(loaded);
    }

    [Test]
    public void 기록이_없으면_기록_없음을_돌려준다()
    {
        // 실행·확인: 저장한 적 없는 이메일은 기록 없음이다.
        AssertEmpty(new PlayerPrefsRouletteRepository(EmailA).Load(3));
    }

    [TestCase(-1)]
    [TestCase(4)]
    public void 남은_횟수가_범위_밖이면_기록_없음을_돌려준다(int remaining)
    {
        // 준비: 남은 횟수가 깨진 기록을 쓴다.
        SetRaw(EmailA, remaining, "2026-12-09");

        // 실행·확인: 기록 없음이다.
        AssertEmpty(new PlayerPrefsRouletteRepository(EmailA).Load(3));
    }

    [TestCase("")]
    [TestCase("어제")]
    [TestCase("2026/12/09")]
    public void 날짜를_읽을_수_없으면_기록_없음을_돌려준다(string date)
    {
        // 준비: 날짜가 깨진 기록을 쓴다.
        SetRaw(EmailA, 1, date);

        // 실행·확인: 기록 없음이다.
        AssertEmpty(new PlayerPrefsRouletteRepository(EmailA).Load(3));
    }

    [Test]
    public void 이메일이_없으면_만들_수_없다()
    {
        // 실행·확인: 계정을 구분할 수 없으면 예외다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsRouletteRepository(string.Empty));
    }
}
