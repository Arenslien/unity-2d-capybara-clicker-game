using System.Collections.Generic;
using NUnit.Framework;

// ServerAttendanceRewardTableSource.ToSpecs가 서버 응답을 AttendanceRewardSpec 목록으로 바꾸고, 쓸 수 없는 응답은 null로 돌려주는지 확인하는 테스트.
public class ServerAttendanceRewardTableSourceTests
{
    // 서버가 실제로 돌려주는 7일 테이블
    private const string ServerBody =
        "{\"rewards\":[" +
        "{\"day\":1,\"type\":\"Gem\",\"amount\":10}," +
        "{\"day\":2,\"type\":\"Gem\",\"amount\":20}," +
        "{\"day\":3,\"type\":\"Gold\",\"amount\":10000}," +
        "{\"day\":4,\"type\":\"Gem\",\"amount\":30}," +
        "{\"day\":5,\"type\":\"Gem\",\"amount\":40}," +
        "{\"day\":6,\"type\":\"Gold\",\"amount\":20000}," +
        "{\"day\":7,\"type\":\"Gem\",\"amount\":100}]}";

    private static ServerResponse Ok(string body) => new ServerResponse(200, body);

    // ---- 정상 ----

    [Test]
    public void 서버_7일_테이블이면_7줄을_일차_순서대로_돌려준다()
    {
        // 실행: 서버 본문을 바꾼다.
        IReadOnlyList<AttendanceRewardSpec> specs = ServerAttendanceRewardTableSource.ToSpecs(Ok(ServerBody));

        // 확인: 7줄이고 1·3·7일차 값이 서버 값과 같다.
        Assert.That(specs, Has.Count.EqualTo(7));
        Assert.That(specs[0].CurrencyType, Is.EqualTo(CurrencyType.Gem));
        Assert.That(specs[0].Amount, Is.EqualTo(10));
        Assert.That(specs[2].CurrencyType, Is.EqualTo(CurrencyType.Gold));
        Assert.That(specs[2].Amount, Is.EqualTo(10000));
        Assert.That(specs[6].CurrencyType, Is.EqualTo(CurrencyType.Gem));
        Assert.That(specs[6].Amount, Is.EqualTo(100));
    }

    [Test]
    public void 서버_테이블로_만든_목록은_AttendanceRewards_검사를_통과한다()
    {
        // 준비: 서버 본문을 바꾼다.
        IReadOnlyList<AttendanceRewardSpec> specs = ServerAttendanceRewardTableSource.ToSpecs(Ok(ServerBody));

        // 실행·확인: 보상 목록을 만들 수 있고 7일차는 젬 100이다.
        AttendanceRewards rewards = new AttendanceRewards(specs);
        Assert.That(rewards.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    // ---- 경계 ----

    [Test]
    public void 재화_이름이_Ruby면_변환은_하고_AttendanceRewards_검사에서_걸린다()
    {
        // 준비: 4일차 재화를 Ruby로 바꾼다(CurrencyType에는 있지만 출석 보상으로는 안 된다).
        string body = ServerBody.Replace("{\"day\":4,\"type\":\"Gem\"", "{\"day\":4,\"type\":\"Ruby\"");

        // 실행: 바꾼다.
        IReadOnlyList<AttendanceRewardSpec> specs = ServerAttendanceRewardTableSource.ToSpecs(Ok(body));

        // 확인: 변환은 되고, 검사는 AttendanceRewards가 막는다.
        Assert.That(specs, Has.Count.EqualTo(7));
        Assert.Throws<System.ArgumentException>(() => new AttendanceRewards(specs));
    }

    [Test]
    public void 줄이_6개면_6줄을_돌려준다()
    {
        // 준비: 7일차 줄을 뺀다(줄 수 검사는 AttendanceRewards가 맡는다).
        string body = ServerBody.Replace(",{\"day\":7,\"type\":\"Gem\",\"amount\":100}", "");

        // 실행·확인: 6줄을 돌려준다.
        Assert.That(ServerAttendanceRewardTableSource.ToSpecs(Ok(body)), Has.Count.EqualTo(6));
    }

    // ---- 예외 ----

    [Test]
    public void 재화_이름이_CurrencyType에_없으면_null을_돌려준다()
    {
        // 준비: 2일차 재화를 Diamond로 바꾼다.
        string body = ServerBody.Replace("{\"day\":2,\"type\":\"Gem\"", "{\"day\":2,\"type\":\"Diamond\"");

        // 실행·확인: null이다.
        Assert.That(ServerAttendanceRewardTableSource.ToSpecs(Ok(body)), Is.Null);
    }

    [Test]
    public void 재화_이름이_숫자_문자열이면_null을_돌려준다()
    {
        // 준비: 1일차 재화를 "1"로 바꾼다(Enum.Parse라면 Gem으로 읽힐 값이다).
        string body = ServerBody.Replace("{\"day\":1,\"type\":\"Gem\"", "{\"day\":1,\"type\":\"1\"");

        // 실행·확인: null이다.
        Assert.That(ServerAttendanceRewardTableSource.ToSpecs(Ok(body)), Is.Null);
    }

    [Test]
    public void 일차_순서가_뒤섞이면_null을_돌려준다()
    {
        // 준비: 1일차와 2일차의 day 값을 바꾼다.
        string body = ServerBody
            .Replace("{\"day\":1,", "{\"day\":X,")
            .Replace("{\"day\":2,", "{\"day\":1,")
            .Replace("{\"day\":X,", "{\"day\":2,");

        // 실행·확인: null이다.
        Assert.That(ServerAttendanceRewardTableSource.ToSpecs(Ok(body)), Is.Null);
    }

    [Test]
    public void rewards_키가_없으면_null을_돌려준다()
    {
        // 실행·확인: 다른 키만 있는 객체면 null이다.
        Assert.That(ServerAttendanceRewardTableSource.ToSpecs(Ok("{\"detail\":\"Not Found\"}")), Is.Null);
    }

    [Test]
    public void 최상위가_배열이면_null을_돌려준다()
    {
        // 실행·확인: 객체가 아닌 JSON이면 null이다.
        Assert.That(ServerAttendanceRewardTableSource.ToSpecs(Ok("[\"result: 5\"]")), Is.Null);
    }

    [Test]
    public void 본문이_비어_있으면_null을_돌려준다()
    {
        // 실행·확인: 빈 본문이면 null이다.
        Assert.That(ServerAttendanceRewardTableSource.ToSpecs(Ok("")), Is.Null);
    }

    [Test]
    public void 연결에_실패한_응답이면_null을_돌려준다()
    {
        // 실행·확인: 상태 코드 0(서버 꺼짐)이면 null이다.
        Assert.That(ServerAttendanceRewardTableSource.ToSpecs(new ServerResponse(0, "")), Is.Null);
    }

    [Test]
    public void 상태_코드가_404면_본문이_정상이어도_null을_돌려준다()
    {
        // 실행·확인: 실패 응답이면 본문을 읽지 않는다.
        Assert.That(ServerAttendanceRewardTableSource.ToSpecs(new ServerResponse(404, ServerBody)), Is.Null);
    }

    [Test]
    public void 응답이_null이면_null을_돌려준다()
    {
        // 실행·확인: null이다.
        Assert.That(ServerAttendanceRewardTableSource.ToSpecs(null), Is.Null);
    }
}
