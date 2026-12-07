using NUnit.Framework;

// 비밀번호 명세가 규칙대로 답하는지 확인하는 테스트.
public class PasswordSpecificationTests
{
    [Test]
    public void 영문과_숫자가_있는_8자는_통과한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 8자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("capy1234");

        // 확인: 통과해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 영문과_숫자가_있는_7자는_통과하지_못한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 최소 길이보다 한 글자 짧은 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("capy123");

        // 확인: 통과하지 못해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 영문과_숫자가_있는_30자는_통과한다()
    {
        // 준비: 명세와 영문 4자에 숫자 26자를 붙인 30자 비밀번호를 만든다.
        PasswordSpecification spec = new PasswordSpecification();
        string password = "capy" + new string('1', 26);

        // 실행: 최대 길이 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy(password);

        // 확인: 통과해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 영문과_숫자가_있는_31자는_통과하지_못한다()
    {
        // 준비: 명세와 영문 4자에 숫자 27자를 붙인 31자 비밀번호를 만든다.
        PasswordSpecification spec = new PasswordSpecification();
        string password = "capy" + new string('1', 27);

        // 실행: 최대 길이보다 한 글자 긴 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy(password);

        // 확인: 통과하지 못해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 영문만_있는_8자는_통과하지_못한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 숫자가 없는 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("capybara");

        // 확인: 통과하지 못해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 숫자만_있는_8자는_통과하지_못한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 영문이 없는 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("12345678");

        // 확인: 통과하지 못해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void null이면_통과하지_못한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: null을 묻는다.
        bool result = spec.IsSatisfiedBy(null);

        // 확인: 예외 없이 통과하지 못해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 빈_글자면_통과하지_못한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 빈 글자를 묻는다.
        bool result = spec.IsSatisfiedBy("");

        // 확인: 통과하지 못해야 한다.
        Assert.That(result, Is.False);
    }
}
