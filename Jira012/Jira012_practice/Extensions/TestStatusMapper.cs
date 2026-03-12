using NUnit.Framework.Interfaces;
using CoreTestStatus = Core.Utilities.ExtentReportHelpers.TestStatus;


namespace Jira012_practice.Extensions
{
    public static class TestStatusMapper
    {
        public static CoreTestStatus ToCoreStatus(this TestStatus status)
        {
            return status switch
            {
                TestStatus.Passed => CoreTestStatus.Passed,
                TestStatus.Failed => CoreTestStatus.Failed,
                TestStatus.Skipped => CoreTestStatus.Skipped,
                TestStatus.Inconclusive => CoreTestStatus.Inconclusive,
                _ => throw new ArgumentOutOfRangeException(nameof(status), $"Unhandled status: {status}")
            };
        }
    }
}