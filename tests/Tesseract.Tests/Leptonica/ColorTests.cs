using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tesseract.Tests.Leptonica
{
    public class ColorTests
    {
#if NETFULL
        [Fact]
        public void Color_CastColorToNetColor()
        {
            var color = new PixColor(100, 150, 200);
            var castColor = (System.Drawing.Color)color;
            Assert.Equal(color.Red, castColor.R);
            Assert.Equal(color.Green, castColor.G);
            Assert.Equal(color.Blue, castColor.B);
            Assert.Equal(color.Alpha, castColor.A);
        }
#endif  

        [Fact]
        public void Color_ConvertColorToNetColor()
        {
            var color = new PixColor(100, 150, 200);
            var castColor = color.ToColor();
            Assert.Equal(color.Red, castColor.R);
            Assert.Equal(color.Green, castColor.G);
            Assert.Equal(color.Blue, castColor.B);
            Assert.Equal(color.Alpha, castColor.A);
        }

        [Fact]
        public void Color_ConvertNetColorToColor()
        {
            var color = System.Drawing.Color.FromArgb(100, 150, 200);
            var castColor = color.ToPixColor();
            Assert.Equal(color.R, castColor.Red);
            Assert.Equal(color.G, castColor.Green);
            Assert.Equal(color.B, castColor.Blue);
            Assert.Equal(color.A, castColor.Alpha);
        }
    }
}
