using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tesseract.Tests.ResultIteratorTests
{
    public class OfAnEmptyPixTests : TesseractTestBase, IDisposable
    {
        private TesseractEngine Engine { get; set; }
        private Pix EmptyPix { get; set; }

        public OfAnEmptyPixTests()
        {
            Engine = CreateEngine();
            EmptyPix = LoadTestPix("Ocr/blank.tif");
        }

        public void Dispose()
        {
            if (EmptyPix != null) {
                EmptyPix.Dispose();
                EmptyPix = null;
            }

            if (Engine != null) {
                Engine.Dispose();
                Engine = null;
            }
        }

        #region Tests

        [Theory]
        [InlineData(PageIteratorLevel.Block)]
        [InlineData(PageIteratorLevel.Para)]
        [InlineData(PageIteratorLevel.TextLine)]
        [InlineData(PageIteratorLevel.Word)]
        [InlineData(PageIteratorLevel.Symbol)]
        public void GetTextReturnNullForEachLevel(PageIteratorLevel level)
        {
            using (var page = Engine.Process(EmptyPix)) {
                using (var iter = page.GetIterator()) {
                    Assert.Null(iter.GetText(level));
                }
            }
        }

        #endregion Tests
    }
}