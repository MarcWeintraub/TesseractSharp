using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tesseract.Tests.Leptonica.PixTests
{
    public class PixATests : TesseractTestBase
    {
        [Fact]
        public void CanCreatePixArray()
        {
            using (var pixA = PixArray.Create(0))
            {
                Assert.Equal(0, pixA.Count);
            }
        }

        [Fact]
        public void CanAddPixToPixArray()
        {
            var sourcePixPath = TestFilePath(@"Ocr/phototest.tif");
            using (var pixA = PixArray.Create(0))
            {
                using (var sourcePix = Pix.LoadFromFile(sourcePixPath))
                {
                    pixA.Add(sourcePix);
                    Assert.Equal(1, pixA.Count);
                    using (var targetPix = pixA.GetPix(0))
                    {
                        Assert.Equal(sourcePix, targetPix);
                    }
                }
            }
        }

        [Fact]
        public void CanRemovePixFromArray()
        {
            var sourcePixPath = TestFilePath(@"Ocr/phototest.tif");
            using (var pixA = PixArray.Create(0))
            {
                using (var sourcePix = Pix.LoadFromFile(sourcePixPath))
                {
                    pixA.Add(sourcePix);
                }

                pixA.Remove(0);
                Assert.Equal(0, pixA.Count);
            }
        }

        [Fact]
        public void CanClearPixArray()
        {
            var sourcePixPath = TestFilePath(@"Ocr/phototest.tif");
            using (var pixA = PixArray.Create(0))
            {
                using (var sourcePix = Pix.LoadFromFile(sourcePixPath))
                {
                    pixA.Add(sourcePix);
                }

                pixA.Clear();

                Assert.Equal(0, pixA.Count);
            }
        }
    }
}
