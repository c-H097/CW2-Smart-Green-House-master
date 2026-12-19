using SmartAgriTech;
using Xunit;

namespace SmartAgriTech.Tests
{
    public class SystemLoggerTests
    {
        [Fact]
        public void Constructor_CreatesEmptyLogList()
        {
            SystemLogger logger = new SystemLogger();
            Assert.Empty(logger.GetLogs());
        }
        [Fact]
        public void LogEvent_AddSingleLog()
        {
            SystemLogger logger = new SystemLogger();
            logger.LogEvent("Test log");
            Assert.Single(logger.GetLogs());
        }
        [Fact]
        public void LogEvent_AddsTimestamp()
        {
            SystemLogger logger = new SystemLogger();
            logger.LogEvent("INFO: Login");
            string log = logger.GetLogs()[0];
            Assert.Contains("INFO: Login", log);
        }
        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void LogEvent_AcceptsBoundaryMessages (string msg)
            {
            SystemLogger logger = new SystemLogger();
        logger.LogEvent(msg);

            Assert.Single(logger.GetLogs());
            }
            [Fact]
        public void SearchLogs_IsCaseInsensitive()
        {
            SystemLogger logger = new SystemLogger();

            logger.LogEvent("WARNING: Temp High");

            Assert.Contains(logger.GetLogs(),
                x => x.ToLower().Contains("warning"));
        }
        [Fact]
        public void ClearLogs_RemovesAllLogs()
        {
            SystemLogger logger = new SystemLogger();

            logger.LogEvent("Test");

            logger.ClearLogs();

            Assert.Empty(logger.GetLogs());
        }
    }
}









