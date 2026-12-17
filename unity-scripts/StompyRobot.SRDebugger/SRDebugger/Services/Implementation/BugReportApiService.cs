using System;
using SRF.Service;

namespace SRDebugger.Services.Implementation;

[Service(typeof(IBugReportService))]
internal class BugReportApiService : IBugReportService
{
	private IBugReporterHandler _handler;

	public bool IsUsable => false;

	public void SetHandler(IBugReporterHandler handler)
	{
	}

	public void SendBugReport(BugReport report, BugReportCompleteCallback completeHandler, IProgress<float> progress = null)
	{
	}
}
