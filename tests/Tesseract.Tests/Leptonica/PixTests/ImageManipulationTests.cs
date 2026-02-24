using System.IO;
using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace Tesseract.Tests.Leptonica.PixTests
{
    public class ImageManipulationTests : TesseractTestBase
    {
        const string ResultsDirectory = @"Results/ImageManipulation/";

        [Fact]
        public void DescewTest()
        {
            var sourcePixPath = TestFilePath(@"Scew/scewed-phototest.png");
            using (var sourcePix = Pix.LoadFromFile(sourcePixPath))
            {
                Scew scew;
                using (var descewedImage = sourcePix.Deskew(new ScewSweep(range: 45), Pix.DefaultBinarySearchReduction, Pix.DefaultBinaryThreshold, out scew))
                {
                    Assert.InRange(scew.Angle, -9.953125F - 0.00001f, -9.953125F + 0.00001f);
                    Assert.InRange(scew.Confidence, 3.782913F - 0.00001f, 3.782913F + 0.00001f);

                    SaveResult(descewedImage, "descewedImage.png");
                }
            }
        }

        [Fact]
        public void OtsuBinarizationTest()
        {
            var sourcePixFilename = TestFilePath(@"Binarization/neo-8bit.png");
            using (var sourcePix = Pix.LoadFromFile(sourcePixFilename))
            {
                using (var binarizedImage = sourcePix.BinarizeOtsuAdaptiveThreshold(200, 200, 10, 10, 0.1F))
                {
                    Assert.NotNull(binarizedImage);
                    Assert.NotEqual(IntPtr.Zero, binarizedImage.Handle.Handle);
                    SaveResult(binarizedImage, "binarizedOtsuImage.png");
                }
            }
        }

        [Fact]
        public void SauvolaBinarizationTest()
        {
            string sourcePixFilename = TestFilePath(@"Binarization/neo-8bit-grayscale.png");
            using (var sourcePix = Pix.LoadFromFile(sourcePixFilename))
            {
                using (var grayscalePix = sourcePix.ConvertRGBToGray(1, 1, 1))
                {
                    using (var binarizedImage = grayscalePix.BinarizeSauvola(10, 0.35f, false))
                    {
                        Assert.NotNull(binarizedImage);
                        Assert.NotEqual(IntPtr.Zero, binarizedImage.Handle.Handle);
                        SaveResult(binarizedImage, "binarizedSauvolaImage.png");
                    }
                }
            }
        }

        [Fact]
        public void SauvolaTiledBinarizationTest()
        {
            string sourcePixFilename = TestFilePath(@"Binarization/neo-8bit-grayscale.png");
            using (var sourcePix = Pix.LoadFromFile(sourcePixFilename))
            {
                using (var grayscalePix = sourcePix.ConvertRGBToGray(1, 1, 1))
                {
                    using (var binarizedImage = grayscalePix.BinarizeSauvolaTiled(10, 0.35f, 2, 2))
                    {
                        Assert.NotNull(binarizedImage);
                        Assert.NotEqual(IntPtr.Zero, binarizedImage.Handle.Handle);
                        SaveResult(binarizedImage, "binarizedSauvolaTiledImage.png");
                    }
                }
            }
        }

        [Fact]
        public void ConvertRGBToGrayTest()
        {
            var sourcePixFilename = TestFilePath(@"Conversion/photo_rgb_32bpp.tif");
            using (var sourcePix = Pix.LoadFromFile(sourcePixFilename))
            using (var grayscaleImage = sourcePix.ConvertRGBToGray())
            {
                Assert.Equal(8, grayscaleImage.Depth);
                SaveResult(grayscaleImage, "grayscaleImage.jpg");
            }
        }

        [Theory]
        [InlineData(45)]
        [InlineData(80)]
        [InlineData(90)]
        [InlineData(180)]
        [InlineData(270)]
        public void Rotate_ShouldBeAbleToRotateImageByXDegrees(float angle)
        {
            const string FileNameFormat = "rotation_{0}degrees.jpg";
            float angleAsRadians = MathHelper.ToRadians(angle);

            var sourcePixFilename = TestFilePath(@"Conversion/photo_rgb_32bpp.tif");
            using (var sourcePix = Pix.LoadFromFile(sourcePixFilename))
            {
                using (var result = sourcePix.Rotate(angleAsRadians, RotationMethod.AreaMap))
                {
                    // TODO: Visualy confirm successful rotation and then setup an assertion to compare that result is the same.
                    var filename = String.Format(FileNameFormat, angle);
                    SaveResult(result, filename);
                }
            }
        }

        [Fact]
        public void RemoveLinesTest()
        {
            var sourcePixFilename = TestFilePath(@"processing/table.png");
            using (var sourcePix = Pix.LoadFromFile(sourcePixFilename))
            {
                // remove horizontal lines
                using (var result = sourcePix.RemoveLines())
                {
                    // rotate 90 degrees cw
                    using (var result1 = result.Rotate90(1))
                    {
                        // effectively remove vertical lines
                        using (var result2 = result1.RemoveLines())
                        {
                            // rotate 90 degrees ccw
                            using (var result3 = result2.Rotate90(-1))
                            {
                                // TODO: Visualy confirm successful rotation and then setup an assertion to compare that result is the same.
                                SaveResult(result3, "tableBordersRemoved.png");
                            }
                        }
                    }
                }
            }
        }

        [Fact]
        public void DespeckleTest()
        {
            var sourcePixFilename = TestFilePath(@"processing/w91frag.jpg");
            using (var sourcePix = Pix.LoadFromFile(sourcePixFilename))
            {
                // remove speckles
                using (var result = sourcePix.Despeckle(Pix.SEL_STR2, 2))
                {
                    // TODO: Visualy confirm successful despeckle and then setup an assertion to compare that result is the same.
                    SaveResult(result, "w91frag-despeckled.png");
                }
            }
        }

        [Theory]
        [InlineData(0.25f)]
        [InlineData(0.5f)]
        [InlineData(0.75f)]
        [InlineData(1f)]
        [InlineData(1.25f)]
        [InlineData(1.5f)]
        [InlineData(1.75f)]
        [InlineData(2f)]
        [InlineData(4f)]
        [InlineData(8f)]
        public void Scale_RGB_ShouldBeScaledBySpecifiedFactor(float scale)
        {
            const string FileNameFormat = "scale_{0}.jpg";

            var sourcePixFilename = TestFilePath(@"Conversion/photo_rgb_32bpp.tif");
            using (var sourcePix = Pix.LoadFromFile(sourcePixFilename))
            {
                using (var result = sourcePix.Scale(scale, scale))
                {
                    Assert.Equal((int)Math.Round(sourcePix.Width * scale), result.Width);
                    Assert.Equal((int)Math.Round(sourcePix.Height * scale), result.Height);

                    // TODO: Visualy confirm successful rotation and then setup an assertion to compare that result is the same.
                    var filename = String.Format(FileNameFormat, scale);
                    SaveResult(result, filename);
                }
            }
        }

        private void SaveResult(Pix result, string filename)
        {
            var runFilename = TestResultRunFile(Path.Combine(ResultsDirectory, filename));
            result.Save(runFilename);
        }
    }
}