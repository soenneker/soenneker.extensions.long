using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Long.Tests;

public class LongExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task DigitCountHandlesDecimalBoundaries()
    {
        for (long power = 1; ; power *= 10)
        {
            foreach (long value in new[] { power - 1, power, power + 1 })
            {
                int expected = value.ToString(System.Globalization.CultureInfo.InvariantCulture).Length;
                await Assert.That(value.DigitCountPositiveOnly()).IsEqualTo(expected);
                await Assert.That((-value).DigitCount()).IsEqualTo(expected);
            }

            if (power > long.MaxValue / 10)
                break;
        }

        await Assert.That(long.MinValue.DigitCount()).IsEqualTo(19);
        await Assert.That(long.MaxValue.DigitCount()).IsEqualTo(19);
    }

    [Test]
    public void Unix_boundary_seconds_match_framework_utc_values()
    {
        foreach (long seconds in new[] { -62_135_596_800L, -1L, 0L, 253_402_300_799L })
        {
            var actual = seconds.ToDateTimeFromUnixTime();
            if (actual.Kind != System.DateTimeKind.Utc || actual != System.DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime)
                throw new System.InvalidOperationException();
        }
    }
}
