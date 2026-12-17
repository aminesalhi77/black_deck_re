namespace SRDebugger.Services;

[NullableContext(1)]
public interface IBugReportService
{

	public bool IsUsable
	{
		 get { } //Length: 0
	}

	public bool get_IsUsable() { }

	public void SendBugReport(BugReport report, BugReportCompleteCallback completeHandler, IProgress<Single> progressCallback = null) { }

	public void SetHandler(IBugReporterHandler handler) { }

}

