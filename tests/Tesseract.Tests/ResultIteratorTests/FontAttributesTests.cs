using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tesseract.Tests.ResultIteratorTests
{
    public class FontAttributesTests : TesseractTestBase, IDisposable
    {
        private TesseractEngine Engine { get; set; }
        private Pix TestImage { get; set; }
        public FontAttributesTests()
        {
            Engine = CreateEngine(mode: EngineMode.TesseractOnly);
            TestImage = LoadTestPix("Ocr/Fonts.tif");
        }

        public void Dispose()
        {
            if (TestImage != null) {
                TestImage.Dispose();
                TestImage = null;
            }

            if (Engine != null) {
                Engine.Dispose();
                Engine = null;
            }
        }

        #region Tests
        [Fact]
        public void GetWordFontAttributesWorks()
        {
            using (var page = Engine.Process(TestImage))
            using (var iter = page.GetIterator()) {
                // font attributes come in this order in the test image:
                // bold, italic, monospace, serif, smallcaps
                //
                // there is no test for underline because in 3.04 IsUnderlined is
                // hard-coded to "false".  See: https://github.com/tesseract-ocr/tesseract/blob/3.04/ccmain/ltrresultiterator.cpp#182
                // Note: GetWordFontAttributes returns null if font failed to be resolved (https://github.com/charlesw/tesseract/issues/607)

                var fontAttrs = iter.GetWordFontAttributes();
                Assert.True(fontAttrs.FontInfo.IsBold);
                Assert.Equal("eng", iter.GetWordRecognitionLanguage());
                //Assert.That(iter.GetWordIsFromDictionary(), Is.True);
                iter.Next(PageIteratorLevel.TextLine, PageIteratorLevel.Word);

                fontAttrs = iter.GetWordFontAttributes();
                Assert.True(fontAttrs.FontInfo.IsItalic);
                iter.Next(PageIteratorLevel.TextLine, PageIteratorLevel.Word);

                fontAttrs = iter.GetWordFontAttributes();
                Assert.True(fontAttrs.FontInfo.IsFixedPitch);
                iter.Next(PageIteratorLevel.TextLine, PageIteratorLevel.Word);

                fontAttrs = iter.GetWordFontAttributes();
                Assert.True(fontAttrs.FontInfo.IsSerif);
                iter.Next(PageIteratorLevel.TextLine, PageIteratorLevel.Word);

                fontAttrs = iter.GetWordFontAttributes();
                Assert.True(fontAttrs.IsSmallCaps);
                iter.Next(PageIteratorLevel.TextLine, PageIteratorLevel.Word);

                Assert.True(iter.GetWordIsNumeric());

                iter.Next(PageIteratorLevel.TextLine, PageIteratorLevel.Word);
                iter.Next(PageIteratorLevel.Word, PageIteratorLevel.Symbol);

                Assert.True(iter.GetSymbolIsSuperscript());

                iter.Next(PageIteratorLevel.TextLine, PageIteratorLevel.Word);
                iter.Next(PageIteratorLevel.Word, PageIteratorLevel.Symbol);

                Assert.True(iter.GetSymbolIsSubscript());
            }
        }
        #endregion Tests
    }
}
