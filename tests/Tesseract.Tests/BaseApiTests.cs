using Xunit;
using System;
using System.Diagnostics;

namespace Tesseract.Tests
{
    public class BaseApiTests
    {
        [Fact]
        public void CanGetVersion()
        {
            var version = Interop.TessApi.BaseApiGetVersion();
            Assert.StartsWith("5.5.0", version);
        }
    }
}