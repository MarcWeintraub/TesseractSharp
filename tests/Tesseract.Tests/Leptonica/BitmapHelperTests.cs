using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tesseract.Tests.Leptonica
{
    public class BitmapHelperTests
    {
        [Fact]
        public void ConvertRgb555ToPixColor()
        {
            ushort originalVal = 0x39EC;
            var convertedValue = BitmapHelper.ConvertRgb555ToRGBA(originalVal);
            Assert.Equal(0x737B63FFu, convertedValue);
        }

        [Theory]
        [InlineData(0xB9EC, 0x737B63FF)]
        [InlineData(0x39EC, 0x737B6300)]
        public void ConvertArgb555ToPixColor(int originalVal, int expectedVal)
        {
            var convertedValue = BitmapHelper.ConvertArgb1555ToRGBA((ushort)originalVal);
            Assert.Equal((uint)expectedVal, convertedValue);
        }

        [Fact]
        public void ConvertRgb565ToPixColor()
        {
            ushort originalVal = 0x73CC;
            var convertedValue = BitmapHelper.ConvertRgb565ToRGBA(originalVal);
            Assert.Equal(0x737963FFu, convertedValue);
        }
    }
}
