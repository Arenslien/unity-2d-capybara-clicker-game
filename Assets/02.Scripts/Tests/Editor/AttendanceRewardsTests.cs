using System;
using System.Collections.Generic;
using NUnit.Framework;

// 출석 보상 테이블 검사와 일차별 보상 계산을 확인하는 테스트.
public class AttendanceRewardsTests
{
    private static List<AttendanceRewardSpec> PlanTable()
    {
        // 기획 테이블: 젬 10 / 젬 20 / 골드 10,000 / 젬 30 / 젬 40 / 골드 20,000 / 젬 50
        return new List<AttendanceRewardSpec>
        {
            new AttendanceRewardSpec(CurrencyType.Gem, 10),
            new AttendanceRewardSpec(CurrencyType.Gem, 20),
            new AttendanceRewardSpec(CurrencyType.Gold, 10000),
            new AttendanceRewardSpec(CurrencyType.Gem, 30),
            new AttendanceRewardSpec(CurrencyType.Gem, 40),
            new AttendanceRewardSpec(CurrencyType.Gold, 20000),
            new AttendanceRewardSpec(CurrencyType.Gem, 50),
        };
    }

    // ---- 정상 ----

    [Test]
    public void Gem_10으로_만들면_CurrencyType은_Gem_Amount는_10이다()
    {
        // 실행: 젬 10으로 보상 한 칸을 만든다.
        AttendanceRewardSpec spec = new AttendanceRewardSpec(CurrencyType.Gem, 10);

        // 확인: 재화 종류는 젬, 금액은 10이다.
        Assert.That(spec.CurrencyType, Is.EqualTo(CurrencyType.Gem));
        Assert.That(spec.Amount, Is.EqualTo(10));
    }

    [Test]
    public void 기획_테이블_일곱_줄이면_예외_없이_만들어진다()
    {
        // 준비: 기획 테이블 일곱 줄을 만든다.
        List<AttendanceRewardSpec> specs = PlanTable();

        // 실행·확인: 예외 없이 만들어진다.
        Assert.DoesNotThrow(() => new AttendanceRewards(specs));
    }

    [Test]
    public void 기획_테이블에서_2일차면_CurrencyGem_20을_돌려준다()
    {
        // 준비: 기획 테이블로 보상 목록을 만든다.
        AttendanceRewards rewards = new AttendanceRewards(PlanTable());

        // 실행: 2일차 보상을 묻는다.
        Currency reward = rewards.GetReward(2);

        // 확인: 젬 20이다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 20)));
    }

    [Test]
    public void 기획_테이블에서_3일차면_CurrencyGold_10000을_돌려준다()
    {
        // 준비: 기획 테이블로 보상 목록을 만든다.
        AttendanceRewards rewards = new AttendanceRewards(PlanTable());

        // 실행: 3일차 보상을 묻는다.
        Currency reward = rewards.GetReward(3);

        // 확인: 골드 10,000이다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 10000)));
    }

    // ---- 경계 ----

    [Test]
    public void 기획_테이블에서_1일차_첫_칸면_CurrencyGem_10을_돌려준다()
    {
        // 준비: 기획 테이블로 보상 목록을 만든다.
        AttendanceRewards rewards = new AttendanceRewards(PlanTable());

        // 실행: 첫 칸인 1일차 보상을 묻는다.
        Currency reward = rewards.GetReward(1);

        // 확인: 젬 10이다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 기획_테이블에서_7일차_마지막_칸면_CurrencyGem_50을_돌려준다()
    {
        // 준비: 기획 테이블로 보상 목록을 만든다.
        AttendanceRewards rewards = new AttendanceRewards(PlanTable());

        // 실행: 마지막 칸인 7일차 보상을 묻는다.
        Currency reward = rewards.GetReward(7);

        // 확인: 젬 50이다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 50)));
    }

    [Test]
    public void GetReward_0일차면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 기획 테이블로 보상 목록을 만든다.
        AttendanceRewards rewards = new AttendanceRewards(PlanTable());

        // 실행·확인: 0일차는 없는 칸이라 막는다.
        Assert.Throws<ArgumentOutOfRangeException>(() => rewards.GetReward(0));
    }

    [Test]
    public void GetReward_8일차면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 기획 테이블로 보상 목록을 만든다.
        AttendanceRewards rewards = new AttendanceRewards(PlanTable());

        // 실행·확인: 8일차는 없는 칸이라 막는다.
        Assert.Throws<ArgumentOutOfRangeException>(() => rewards.GetReward(8));
    }

    [Test]
    public void AttendanceRewards_6줄이면_ArgumentException을_던진다()
    {
        // 준비: 기획 테이블에서 마지막 줄을 빼 6줄로 만든다.
        List<AttendanceRewardSpec> specs = PlanTable();
        specs.RemoveAt(6);

        // 실행·확인: 7줄이 아니라 막는다.
        Assert.Throws<ArgumentException>(() => new AttendanceRewards(specs));
    }

    [Test]
    public void AttendanceRewards_8줄이면_ArgumentException을_던진다()
    {
        // 준비: 기획 테이블에 한 줄을 더해 8줄로 만든다.
        List<AttendanceRewardSpec> specs = PlanTable();
        specs.Add(new AttendanceRewardSpec(CurrencyType.Gem, 60));

        // 실행·확인: 7줄이 아니라 막는다.
        Assert.Throws<ArgumentException>(() => new AttendanceRewards(specs));
    }

    [Test]
    public void AttendanceRewards_7줄_가운데_한_줄의_금액이_0이면_ArgumentException을_던진다()
    {
        // 준비: 기획 테이블의 2일차 금액을 0으로 바꾼다.
        List<AttendanceRewardSpec> specs = PlanTable();
        specs[1] = new AttendanceRewardSpec(CurrencyType.Gem, 0);

        // 실행·확인: 금액이 0보다 크지 않아 막는다.
        Assert.Throws<ArgumentException>(() => new AttendanceRewards(specs));
    }

    [Test]
    public void AttendanceRewards_7줄이_모두_골드_1이면_예외_없이_만들어진다()
    {
        // 준비: 골드 1만 일곱 줄 만든다.
        List<AttendanceRewardSpec> specs = new List<AttendanceRewardSpec>();
        for (int i = 0; i < 7; i++)
        {
            specs.Add(new AttendanceRewardSpec(CurrencyType.Gold, 1));
        }

        // 실행·확인: 재화 한 종류만, 금액 1이어도 만들어진다.
        Assert.DoesNotThrow(() => new AttendanceRewards(specs));
    }

    // ---- 예외 ----

    [Test]
    public void specs가_null이면_ArgumentNullException을_던진다()
    {
        // 실행·확인: 목록이 없으면 막는다.
        Assert.Throws<ArgumentNullException>(() => new AttendanceRewards(null));
    }

    [Test]
    public void 빈_목록이면_ArgumentException을_던진다()
    {
        // 준비: 빈 목록을 만든다.
        List<AttendanceRewardSpec> specs = new List<AttendanceRewardSpec>();

        // 실행·확인: 7줄이 아니라 막는다.
        Assert.Throws<ArgumentException>(() => new AttendanceRewards(specs));
    }

    [Test]
    public void AttendanceRewards_3일차_줄이_null이면_ArgumentException을_던지고_메시지에_3일차가_있다()
    {
        // 준비: 기획 테이블의 3일차 줄을 null로 바꾼다.
        List<AttendanceRewardSpec> specs = PlanTable();
        specs[2] = null;

        // 실행: 보상 목록을 만든다.
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AttendanceRewards(specs));

        // 확인: 메시지에 3일차가 있다.
        Assert.That(exception.Message, Does.Contain("3일차"));
    }

    [Test]
    public void AttendanceRewards_4일차_재화가_Ruby면_ArgumentException을_던지고_메시지에_4일차가_있다()
    {
        // 준비: 기획 테이블의 4일차 재화를 루비로 바꾼다.
        List<AttendanceRewardSpec> specs = PlanTable();
        specs[3] = new AttendanceRewardSpec(CurrencyType.Ruby, 30);

        // 실행: 보상 목록을 만든다.
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AttendanceRewards(specs));

        // 확인: 메시지에 4일차가 있다.
        Assert.That(exception.Message, Does.Contain("4일차"));
    }

    [Test]
    public void 재화가_CurrencyTypeCount인_줄이_있으면_ArgumentException을_던진다()
    {
        // 준비: 기획 테이블의 1일차 재화를 Count로 바꾼다.
        List<AttendanceRewardSpec> specs = PlanTable();
        specs[0] = new AttendanceRewardSpec(CurrencyType.Count, 10);

        // 실행·확인: 골드·젬이 아니라 막는다.
        Assert.Throws<ArgumentException>(() => new AttendanceRewards(specs));
    }

    [Test]
    public void 금액이_음수_10인_줄이_있으면_ArgumentException을_던진다()
    {
        // 준비: 기획 테이블의 1일차 금액을 -10으로 바꾼다.
        List<AttendanceRewardSpec> specs = PlanTable();
        specs[0] = new AttendanceRewardSpec(CurrencyType.Gem, -10);

        // 실행·확인: 금액이 음수라 막는다.
        Assert.Throws<ArgumentException>(() => new AttendanceRewards(specs));
    }

    [Test]
    public void 금액이_doubleNaN인_줄이_있으면_ArgumentException을_던진다()
    {
        // 준비: 기획 테이블의 1일차 금액을 NaN으로 바꾼다.
        List<AttendanceRewardSpec> specs = PlanTable();
        specs[0] = new AttendanceRewardSpec(CurrencyType.Gem, double.NaN);

        // 실행·확인: 금액이 숫자가 아니라 막는다.
        Assert.Throws<ArgumentException>(() => new AttendanceRewards(specs));
    }

    [Test]
    public void 금액이_doublePositiveInfinity인_줄이_있으면_ArgumentException을_던진다()
    {
        // 준비: 기획 테이블의 1일차 금액을 무한대로 바꾼다.
        List<AttendanceRewardSpec> specs = PlanTable();
        specs[0] = new AttendanceRewardSpec(CurrencyType.Gem, double.PositiveInfinity);

        // 실행·확인: 금액이 유한하지 않아 막는다.
        Assert.Throws<ArgumentException>(() => new AttendanceRewards(specs));
    }
}
