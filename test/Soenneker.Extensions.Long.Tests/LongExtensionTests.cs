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
}
