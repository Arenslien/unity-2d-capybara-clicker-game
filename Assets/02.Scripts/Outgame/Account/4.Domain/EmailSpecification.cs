using System.Text.RegularExpressions;

// 이메일이 「이름@도메인.끝」 꼴인지 답하는 명세.
public sealed class EmailSpecification : ISpecification<string>
{
    // 「이름@도메인.끝」 꼴: 공백과 @가 없는 이름, 점으로 이어진 도메인.
    private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$", RegexOptions.Compiled);

    public string ErrorMessage => "이메일은 「이름@도메인.끝」 꼴이어야 합니다.";

    public bool IsSatisfiedBy(string candidate)
    {
        // 비어 있으면 규칙을 지키지 않은 것으로 본다.
        if (candidate == null)
        {
            return false;
        }

        // 앞뒤 공백을 뺀 값이 이메일 꼴인지 본다.
        return EmailPattern.IsMatch(candidate.Trim());
    }
}
