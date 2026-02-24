using Xunit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tesseract.Tests
{
    public class ResultRendererTests : TesseractTestBase, IDisposable
    {
        #region Test setup and teardown

        private TesseractEngine _engine;

        public ResultRendererTests()
        {
            _engine = CreateEngine();
        }

        public void Dispose()
        {
            if (_engine != null) {
                _engine.Dispose();
                _engine = null;
            }
        }

        #endregion Test setup and teardown

        [Fact]
        public void CanRenderResultsIntoTextFile()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/Text/phototest");
            using (var renderer = ResultRenderer.CreateTextRenderer(resultPath)) {
                var examplePixPath = TestFilePath("Ocr/phototest.tif");
                ProcessFile(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "txt");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a Text file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }

        [Fact]
        public void CanRenderResultsIntoPdfFile()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/PDF/phototest");
            using (var renderer = ResultRenderer.CreatePdfRenderer(resultPath, DataPath, false)) {
                var examplePixPath = TestFilePath("Ocr/phototest.tif");
                ProcessFile(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "pdf");
            using (var renderer = ResultRenderer.CreatePdfRenderer(resultPath, DataPath, false))
            {
                var examplePixPath = TestFilePath("Ocr/phototest.tif");
                ProcessImageFile(renderer, examplePixPath);
            }
            
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a PDF file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }

        [Fact]
        public void CanRenderResultsIntoPdfFile1()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/PDF/phototest");
            using (var renderer = ResultRenderer.CreatePdfRenderer(resultPath, DataPath, false))
            {
                var examplePixPath = TestFilePath("Ocr/phototest.tif");
                ProcessImageFile(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "pdf");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a PDF file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }

        [Fact]
        public void CanRenderMultiplePageDocumentToPdfFile()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/PDF/multi-page");
            using (var renderer = ResultRenderer.CreatePdfRenderer(resultPath, DataPath, false)) {
                var examplePixPath = TestFilePath("processing/multi-page.tif");
                ProcessMultipageTiff(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "pdf");
            using (var renderer = ResultRenderer.CreatePdfRenderer(resultPath, DataPath, false))
            {
                var examplePixPath = TestFilePath("processing/multi-page.tif");
                ProcessImageFile(renderer, examplePixPath);
            }
            
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a PDF file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }

        [Fact]
        public void CanRenderMultiplePageDocumentToPdfFile1()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/PDF/multi-page");
            using (var renderer = ResultRenderer.CreatePdfRenderer(resultPath, DataPath, false))
            {
                var examplePixPath = TestFilePath("processing/multi-page.tif");
                ProcessImageFile(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "pdf");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a PDF file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }

        [Fact]
        public void CanRenderResultsIntoHOcrFile()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/HOCR/phototest");
            using (var renderer = ResultRenderer.CreateHOcrRenderer(resultPath)) {
                var examplePixPath = TestFilePath("Ocr/phototest.tif");
                ProcessFile(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "hocr");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a HOCR file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }

        [Fact]
        public void CanRenderResultsIntoUnlvFile()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/UNLV/phototest");
            using (var renderer = ResultRenderer.CreateUnlvRenderer(resultPath)) {
                var examplePixPath = TestFilePath("Ocr/phototest.tif");
                ProcessFile(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "unlv");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a Unlv file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }

        [Fact]
        public void CanRenderResultsIntoAltoFile()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/Alto/phototest");
            using (var renderer = ResultRenderer.CreateAltoRenderer(resultPath))
            {
                var examplePixPath = TestFilePath("Ocr/phototest.tif");
                ProcessFile(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "xml");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected an xml file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }


        [Fact]
        public void CanRenderResultsIntoTsvFile()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/Tsv/phototest");
            using (var renderer = ResultRenderer.CreateTsvRenderer(resultPath))
            {
                var examplePixPath = TestFilePath("Ocr/phototest.tif");
                ProcessFile(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "tsv");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a Tsv file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }

        [Fact]
        public void CanRenderResultsIntoLSTMBoxFile()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/LSTMBox/phototest");
            using (var renderer = ResultRenderer.CreateLSTMBoxRenderer(resultPath))
            {
                var examplePixPath = TestFilePath("Ocr/phototest.tif");
                ProcessFile(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "box");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a box file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }

        [Fact]
        public void CanRenderResultsIntoWordStrBoxFile()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/WordStrBox/phototest");
            using (var renderer = ResultRenderer.CreateWordStrBoxRenderer(resultPath))
            {
                var examplePixPath = TestFilePath("Ocr/phototest.tif");
                ProcessFile(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "box");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a box file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }

        [Fact]
        public void CanRenderResultsIntoBoxFile()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/Box/phototest");
            using (var renderer = ResultRenderer.CreateBoxRenderer(resultPath)) {
                var examplePixPath = TestFilePath("Ocr/phototest.tif");
                ProcessFile(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "box");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a Box file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }

        [Fact]
        public void CanRenderResultsIntoMultipleOutputFormats()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/PDF/phototest");
            List<RenderedFormat> formats = new List<RenderedFormat> { RenderedFormat.HOCR, RenderedFormat.PDF_TEXTONLY, RenderedFormat.TEXT };
            using (var renderer = new AggregateResultRenderer(ResultRenderer.CreateRenderers(resultPath, DataPath, formats)))
            {
                var examplePixPath = TestFilePath("Ocr/phototest.tif");
                ProcessFile(renderer, examplePixPath);
            }

            var expectedOutputFilename = Path.ChangeExtension(resultPath, "pdf");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a PDF file \"{expectedOutputFilename}\" to have been created; but none was found.");
            expectedOutputFilename = Path.ChangeExtension(resultPath, "hocr");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a HOCR file \"{expectedOutputFilename}\" to have been created; but none was found.");
            expectedOutputFilename = Path.ChangeExtension(resultPath, "txt");
            Assert.True(File.Exists(expectedOutputFilename), $"Expected a TEXT file \"{expectedOutputFilename}\" to have been created; but none was found.");
        }

        [Fact]
        public void CanRenderMultiplePageDocumentIntoMultipleResultRenderers()
        {
            var resultPath = TestResultRunFile(@"ResultRenderers/Aggregate/multi-page");
            using (var renderer = new AggregateResultRenderer(ResultRenderer.CreatePdfRenderer(resultPath, DataPath, false), ResultRenderer.CreateTextRenderer(resultPath))) {
                var examplePixPath = TestFilePath("processing/multi-page.tif");
                ProcessMultipageTiff(renderer, examplePixPath);
            }

            var expectedPdfOutputFilename = Path.ChangeExtension(resultPath, "pdf");
            Assert.True(File.Exists(expectedPdfOutputFilename), $"Expected a PDF file \"{expectedPdfOutputFilename}\" to have been created; but none was found.");

            var expectedTxtOutputFilename = Path.ChangeExtension(resultPath, "txt");
            Assert.True(File.Exists(expectedTxtOutputFilename), $"Expected a Text file \"{expectedTxtOutputFilename}\" to have been created; but none was found.");
        }

        private void ProcessMultipageTiff(IResultRenderer renderer, string filename)
        {
            var imageName = Path.GetFileNameWithoutExtension(filename);
            using (var pixA = PixArray.LoadMultiPageTiffFromFile(filename)) {
                int expectedPageNumber = -1;
                using (renderer.BeginDocument(imageName)) {
                    Assert.Equal(expectedPageNumber, renderer.PageNumber);
                    foreach (var pix in pixA) {
                        using (var page = _engine.Process(pix, imageName)) {
                            var addedPage = renderer.AddPage(page);
                            expectedPageNumber++;

                            Assert.True(addedPage);
                            Assert.Equal(expectedPageNumber, renderer.PageNumber);
                        }
                    }
                }

                Assert.Equal(expectedPageNumber, renderer.PageNumber);
            }
        }

        private void ProcessFile(IResultRenderer renderer, string filename)
        {
            var imageName = Path.GetFileNameWithoutExtension(filename);
            using (var pix = Pix.LoadFromFile(filename)) {
                using (renderer.BeginDocument(imageName)) {
                    Assert.Equal(-1, renderer.PageNumber);
                    using (var page = _engine.Process(pix, imageName)) {
                        var addedPage = renderer.AddPage(page);

                        Assert.True(addedPage);
                        Assert.Equal(0, renderer.PageNumber);
                    }
                }

                Assert.Equal(0, renderer.PageNumber);
            }
        }

        private void ProcessImageFile(IResultRenderer renderer, string filename)
        {
            var imageName = Path.GetFileNameWithoutExtension(filename);
            using (var pixA = ReadImageFileIntoPixArray(filename))
            {
                int expectedPageNumber = -1;
                using (renderer.BeginDocument(imageName))
                {
                    Assert.Equal(expectedPageNumber, renderer.PageNumber);
                    foreach (var pix in pixA)
                    {
                        using (var page = _engine.Process(pix, imageName))
                        {
                            var addedPage = renderer.AddPage(page);
                            expectedPageNumber++;

                            Assert.True(addedPage);
                            Assert.Equal(expectedPageNumber, renderer.PageNumber);
                        }
                    }
                }

                Assert.Equal(expectedPageNumber, renderer.PageNumber);
            }
        }

        private PixArray ReadImageFileIntoPixArray(string filename)
        {
            if (filename.ToLower().EndsWith(".tif") || filename.ToLower().EndsWith(".tiff"))
            {
                return PixArray.LoadMultiPageTiffFromFile(filename);
            }
            else
            {
                PixArray pa = PixArray.Create(0);
                pa.Add(Pix.LoadFromFile(filename));
                return pa;
            }
        }
    }
}