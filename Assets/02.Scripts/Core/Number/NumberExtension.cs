using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 단위를 붙여 줄여 적는 확장 메서드
public static class NumberExtension
{
    private static readonly string[] Suffixes =
    {
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"
    };

    public static string ToFormattedString(this double value)
    {
        // 1000으로 나눌 수 있는 만큼 나누며 단위를 올린다
        int unitIndex = 0;
        double scaled = value;
        while (scaled >= 1000 && unitIndex < Suffixes.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
        }

        // 자릿수에 맞춰 반올림하고, 반올림으로 자릿수가 바뀌면 바뀐 자릿수로 다시 반올림한다
        int decimals = GetDecimals(scaled, unitIndex);
        double rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);
        decimals = GetDecimals(rounded, unitIndex);
        rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);

        // 반올림해서 1000이 되면 다음 단위로 올린다
        if (rounded >= 1000 && unitIndex < Suffixes.Length - 1)
        {
            unitIndex++;
            decimals = 2;
            rounded = Math.Round(rounded / 1000, decimals, MidpointRounding.AwayFromZero);
        }

        // 기기 언어와 관계없이 마침표 소수점으로 적고 단위를 붙인다
        return rounded.ToString("F" + decimals, CultureInfo.InvariantCulture) + Suffixes[unitIndex];
    }

    private static int GetDecimals(double scaled, int unitIndex)
    {
        // 단위가 없으면 소수 없이, 있으면 크기에 따라 0~2자리로 적는다
        if (unitIndex == 0 || scaled >= 100) return 0;
        if (scaled >= 10) return 1;
        return 2;
    }
}
