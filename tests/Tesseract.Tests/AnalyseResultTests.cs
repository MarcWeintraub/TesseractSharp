using Xunit;
using System;
using System.IO;

namespace Tesseract.Tests
{
    public class AnalyseResultTests : TesseractTestBase, IDisposable
    {
        private string ResultsDirectory
        {
            get { return TestResultPath(@"Analysis/"); }
        }

        private const string ExampleImagePath = @"Ocr/phototest.tif";

        #region Setup\TearDown

        private TesseractEngine engine;

        public AnalyseResultTests()
        {
            if (!Directory.Exists(ResultsDirectory)) Directory.CreateDirectory(ResultsDirectory);

            engine = CreateEngine("osd");
        }

        public void Dispose()
        {
            if (engine != null) {
                engine.Dispose();
                engine = null;
            }
        }

        #endregion Setup\TearDown

        #region Tests

        [Theory]
        [InlineData(null)]
        [InlineData(90f)]
        [InlineData(180f)]
        public void AnalyseLayout_RotatedImage(float? angle)
        {
            var exampleImagePath = TestFilePath("Ocr/phototest.tif");
            using (var img = LoadTestImage(ExampleImagePath)) {
                using (var rotatedImage = angle.HasValue ? img.Rotate(MathHelper.ToRadians(angle.Value)) : img.Clone()) {
                    rotatedImage.Save(TestResultRunFile(String.Format(@"AnalyseResult/AnalyseLayout_RotateImage_{0}.png", angle)));

                    engine.DefaultPageSegMode = PageSegMode.AutoOsd;
                    using (var page = engine.Process(rotatedImage)) {
                        using (var pageLayout = page.GetIterator()) {
                            pageLayout.Begin();
                            do {
                                var result = pageLayout.GetProperties();
                                Orientation orient;
                                float deskew;

                                ExpectedOrientation(angle.HasValue? angle.Value : 0, out orient, out deskew);
                                Assert.Equal(orient, result.Orientation);

                                if(angle.HasValue) {
                                    if (angle == 180f) {
                                        // This isn't correct...
                                        Assert.Equal(WritingDirection.LeftToRight, result.WritingDirection);
                                        Assert.Equal(TextLineOrder.TopToBottom, result.TextLineOrder);
                                } else if (angle == 90f) {
                                        Assert.Equal(WritingDirection.LeftToRight, result.WritingDirection);
                                        Assert.Equal(TextLineOrder.TopToBottom, result.TextLineOrder);
                                    } else {
                                        Assert.Fail("Angle not supported.");
                                    }
                                } else {
                                    Assert.Equal(WritingDirection.LeftToRight, result.WritingDirection);
                                    Assert.Equal(TextLineOrder.TopToBottom, result.TextLineOrder);
                                }                               
                            } while (pageLayout.Next(PageIteratorLevel.Block));
                        }
                    }
                }
            }
        }

        [Theory]
        [InlineData(PageSegMode.Auto)]
        [InlineData(PageSegMode.AutoOnly)]
        [InlineData(PageSegMode.AutoOsd)]
        [InlineData(PageSegMode.CircleWord)]
        [InlineData(PageSegMode.OsdOnly)]
        [InlineData(PageSegMode.SingleBlock)]
        [InlineData(PageSegMode.SingleBlockVertText)]
        [InlineData(PageSegMode.SingleChar)]
        [InlineData(PageSegMode.SingleColumn)]
        [InlineData(PageSegMode.SingleLine)]
        [InlineData(PageSegMode.SingleWord)]
        public void CanDetectOrientationForMode(PageSegMode pageSegMode)
        {
            using (var img = LoadTestImage(ExampleImagePath)) {
                using (var rotatedPix = img.Rotate((float)Math.PI)) {
                    using (var page = engine.Process(rotatedPix, pageSegMode)) {
                        int orientation;
                        float confidence;
                        string scriptName;
                        float scriptConfidence;

                        page.DetectBestOrientationAndScript(out orientation, out confidence, out scriptName, out scriptConfidence);

                        Assert.Equal(180, orientation);
                        Assert.Equal("Latin", scriptName);
                    }
                }
            }
        }

        [Theory]
        [InlineData(0)]
        [InlineData(90)]
        [InlineData(180)]
        [InlineData(270)]
        public void DetectOrientation_Degrees_RotatedImage(int expectedOrientation)
        {
            using (var img = LoadTestImage(ExampleImagePath)) {
                using (var rotatedPix = img.Rotate((float)expectedOrientation / 360 * (float)Math.PI * 2)) {
                    using (var page = engine.Process(rotatedPix, PageSegMode.OsdOnly)) {

                        int orientation;
                        float confidence;
                        string scriptName;
                        float scriptConfidence;

                        page.DetectBestOrientationAndScript(out orientation, out confidence, out scriptName, out scriptConfidence);

                        Assert.Equal(expectedOrientation, orientation);
                        Assert.Equal("Latin", scriptName);
                    }
                }
            }
        }

        [Theory]
        [InlineData(0)]
        [InlineData(90)]
        [InlineData(180)]
        [InlineData(270)]
        public void DetectOrientation_Legacy_RotatedImage(int expectedOrientationDegrees)
        {
            using (var img = LoadTestImage(ExampleImagePath)) {
                using (var rotatedPix = img.Rotate((float)expectedOrientationDegrees / 360 * (float)Math.PI * 2)) {
                    using (var page = engine.Process(rotatedPix, PageSegMode.OsdOnly)) {
                        Orientation orientation;
                        float confidence;

                        page.DetectBestOrientation(out orientation, out confidence);
                        
                        Orientation expectedOrientation;
                        float expectedDeskew;
                        ExpectedOrientation(expectedOrientationDegrees, out expectedOrientation, out expectedDeskew);

                        Assert.Equal(expectedOrientation, orientation);
                    }
                }
            }
        }


        [Theory]
        [InlineData(PageIteratorLevel.Block, 0)]
        [InlineData(PageIteratorLevel.Block, 3)]
        [InlineData(PageIteratorLevel.Para, 0)]
        [InlineData(PageIteratorLevel.Para, 3)]
        [InlineData(PageIteratorLevel.TextLine, 0)]
        [InlineData(PageIteratorLevel.TextLine, 3)]
        [InlineData(PageIteratorLevel.Word, 0)]
        [InlineData(PageIteratorLevel.Word, 3)]
        [InlineData(PageIteratorLevel.Symbol, 0)]
        [InlineData(PageIteratorLevel.Symbol, 3)]
        public void GetImage(PageIteratorLevel level, int padding)
        {
            using (var img = LoadTestImage(ExampleImagePath)) {
                using (var page = engine.Process(img)) {
                    using (var pageLayout = page.GetIterator()) {
                        pageLayout.Begin();
                        // get symbol
                        int x, y;
                        using (var elementImg = pageLayout.GetImage(level, padding, out x, out y)) {
                            var elementImgFilename = String.Format(@"AnalyseResult/GetImage/ResultIterator_Image_{0}_{1}_at_({2},{3}).png", level, padding, x, y);

                            // TODO: Ensure generated pix is equal to expected pix, only saving it if it's not.
                            var destFilename = TestResultRunFile(elementImgFilename);
                            elementImg.Save(destFilename, ImageFormat.Png);                           
                        }
                    }
                }
            }
        }

        #endregion Tests

        #region Helpers


        private void ExpectedOrientation(float rotation, out Orientation orientation, out float deskew)
        {
            rotation = rotation % 360f;
            rotation = rotation < 0 ? rotation + 360 : rotation;

            if (rotation >= 315 || rotation < 45) {
                orientation = Orientation.PageUp;
                deskew = -rotation;
            } else if (rotation >= 45 && rotation < 135) {
                orientation = Orientation.PageRight;
                deskew = 90 - rotation;
            } else if (rotation >= 135 && rotation < 225) {
                orientation = Orientation.PageDown;
                deskew = 180 - rotation;
            } else if (rotation >= 225 && rotation < 315) {
                orientation = Orientation.PageLeft;
                deskew = 270 - rotation;
            } else {
                throw new ArgumentOutOfRangeException("rotation");
            }
        }

        private Pix LoadTestImage(string path)
        {
            var fullExampleImagePath = TestFilePath(path);
            return Pix.LoadFromFile(fullExampleImagePath);
        }

        #endregion
    }
}