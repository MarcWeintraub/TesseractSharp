using Xunit;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tesseract.Tests.Leptonica
{
    public class ConvertBitmapToPixTests : TesseractTestBase
    {
        // Test for [Issue #166](https://github.com/charlesw/tesseract/issues/166)
        [Fact]
        public unsafe void Convert_ScaledBitmapToPix()
        {            
            var sourceFilePath = TestFilePath("Conversion/photo_rgb_32bpp.tif");
            var bitmapConverter = new BitmapToPixConverter();
            using (var source = new Bitmap(sourceFilePath)) {
                using (var scaledSource = new Bitmap(source, new Size(source.Width * 2, source.Height * 2))) {
                    Assert.Equal(32, scaledSource.GetBPP());
                    using (var dest = bitmapConverter.Convert(scaledSource)) {
                        dest.Save(TestResultRunFile("Conversion/ScaledBitmapToPix_rgb_32bpp.tif"), ImageFormat.Tiff);

                        AssertAreEquivalent(scaledSource, dest, true);
                    }
                }
            }
        }

        [Theory]
        [InlineData(PixelFormat.Format1bppIndexed)] // Note: 1bpp will not save pixmap when writing out the result, this is a limitation of leptonica (see pixWriteToTiffStream)
        [InlineData(PixelFormat.Format8bppIndexed)]
        [InlineData(PixelFormat.Format32bppRgb)]
        [InlineData(PixelFormat.Format32bppArgb)]
        public unsafe void Convert_BitmapToPix(PixelFormat pixelFormat)
        {
            int depth = Image.GetPixelFormatSize(pixelFormat);
            string pixType;
            if (depth < 16) pixType = "palette";
            else if (depth == 16) pixType = "grayscale";
            else pixType = Image.IsAlphaPixelFormat(pixelFormat) ? "argb" : "rgb";

            var sourceFile = String.Format("Conversion/photo_{0}_{1}bpp.tif", pixType, depth);
            var sourceFilePath = TestFilePath(sourceFile);
            var bitmapConverter = new BitmapToPixConverter();
            using (var source = new Bitmap(sourceFilePath)) {
                Assert.Equal(pixelFormat, source.PixelFormat);
                Assert.Equal(depth, source.GetBPP());
                using (var dest = bitmapConverter.Convert(source)) {
                    var destFilename = String.Format("Conversion/BitmapToPix_{0}_{1}bpp.tif", pixType, depth);
                    dest.Save(TestResultRunFile(destFilename), ImageFormat.Tiff);

                    AssertAreEquivalent(source, dest, true);
                }
            }
        }

        /// <summary>
        /// Test case for https://github.com/charlesw/tesseract/issues/180
        /// </summary>
        [Fact]
        public unsafe void Convert_BitmapToPix_Format8bppIndexed()
        {
            var sourceFile = TestFilePath("Conversion/photo_palette_8bpp.png");
            var bitmapConverter = new BitmapToPixConverter();
            using (var source = new Bitmap(sourceFile)) {
                Assert.Equal(8, source.GetBPP());
                Assert.Equal(PixelFormat.Format8bppIndexed, source.PixelFormat);
                using (var dest = bitmapConverter.Convert(source)) {
                    var destFilename = TestResultRunFile("Conversion/BitmapToPix_palette_8bpp.png");
                    dest.Save(destFilename, ImageFormat.Png);

                    AssertAreEquivalent(source, dest, true);
                }
            }
        }

        [Theory]
        [InlineData(1, true, false)]
        [InlineData(8, false, false)]
        [InlineData(32, false, true)]
        [InlineData(32, false, false)]
        public unsafe void Convert_PixToBitmap(int depth, bool isGrayscale, bool includeAlpha)
        {
            bool hasPalette = depth < 16 && !isGrayscale;
            string pixType;
            if (isGrayscale) pixType = "grayscale";
            else if (hasPalette) pixType = "palette";
            else pixType = "rgb";

            var sourceFile = TestFilePath(String.Format("Conversion/photo_{0}_{1}bpp.tif", pixType, depth));
            var converter = new PixToBitmapConverter();
            using (var source = Pix.LoadFromFile(sourceFile)) {
                Assert.Equal(depth, source.Depth);
                if (hasPalette) {
                    Assert.NotNull(source.Colormap);
                } else {
                    Assert.Null(source.Colormap);
                }
                using (var dest = converter.Convert(source, includeAlpha)) {
                    var destFilename = TestResultRunFile(String.Format("Conversion/PixToBitmap_{0}_{1}bpp.tif", pixType, depth));
                    dest.Save(destFilename, System.Drawing.Imaging.ImageFormat.Tiff);

                    AssertAreEquivalent(dest, source, includeAlpha);
                }
            }
        }
        
        private void AssertAreEquivalent(Bitmap bmp, Pix pix, bool checkAlpha)
        {
            // verify img metadata
            Assert.Equal(bmp.Width, pix.Width);
            Assert.Equal(bmp.Height, pix.Height);
            //Assert.That(pix.Resolution.X, Is.EqualTo(bmp.HorizontalResolution));
            //Assert.That(pix.Resolution.Y, Is.EqualTo(bmp.VerticalResolution));

            // do some random sampling over image
            var height = pix.Height;
            var width = pix.Width;
            for (int y = 0; y < height; y += height) {
                for (int x = 0; x < width; x += width) {
                    PixColor sourcePixel = bmp.GetPixel(x, y).ToPixColor();
                    PixColor destPixel = GetPixel(pix, x, y);
                    if (checkAlpha) {
                        Assert.Equal(sourcePixel, destPixel);
                    } else {
                        Assert.Equal(sourcePixel.Red, destPixel.Red);
                        Assert.Equal(sourcePixel.Green, destPixel.Green);
                        Assert.Equal(sourcePixel.Blue, destPixel.Blue);
                    }
                }
            }
        }
        
        private unsafe PixColor GetPixel(Pix pix, int x, int y)
        {
            var pixDepth = pix.Depth;
            var pixData = pix.GetData();
            var pixLine = (uint*)pixData.Data + pixData.WordsPerLine * y;
            uint pixValue;
            if (pixDepth == 1) {
                pixValue = PixData.GetDataBit(pixLine, x);
            } else if (pixDepth == 4) {
                pixValue = PixData.GetDataQBit(pixLine, x);
            } else if (pixDepth == 8) {
                pixValue = PixData.GetDataByte(pixLine, x);
            } else if (pixDepth == 32) {
                pixValue = PixData.GetDataFourByte(pixLine, x);
            } else {
                throw new ArgumentException(String.Format("Bit depth of {0} is not supported.", pix.Depth), "pix");
            }

            if (pix.Colormap != null) {
                return pix.Colormap[(int)pixValue];
            } else {
                if (pixDepth == 32) {
                    return PixColor.FromRgba(pixValue);
                } else {
                    byte grayscale = (byte)(pixValue * 255 / ((1 << 16) - 1));
                    return new PixColor(grayscale, grayscale, grayscale);
                }
            }
        }
    }
}
