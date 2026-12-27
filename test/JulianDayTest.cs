using Lunar;
using Xunit;

namespace test
{
    /// <summary>
    /// 儒略日
    /// </summary>
    public class JulianDayTest
    {
        
        [Fact]
        public void Test1()
        {
            Assert.Equal(2459045.5, Solar.FromYmdHms(2020, 7, 15).JulianDay);
        }

        [Fact]
        public void Test2()
        {
            Assert.Equal("2020-07-15 00:00:00", Solar.FromJulianDay(2459045.5).YmdHms);
        }

        [Fact]
        public void Test3()
        {
            Assert.Equal("1582-10-15 00:00:00", Solar.FromJulianDay(2299160.499999).YmdHms);
            Assert.Equal("2027-03-01 00:00:00", Solar.FromJulianDay(2461465.499999).YmdHms);
            Assert.Equal("2028-03-01 00:00:00", Solar.FromJulianDay(2461831.499999).YmdHms);
        }
    }
}