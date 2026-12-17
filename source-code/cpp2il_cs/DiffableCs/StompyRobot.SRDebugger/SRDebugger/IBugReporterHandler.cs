namespace SRDebugger;

[NullableContext(1)]
public interface IBugReporterHandler
{

	public bool IsUsable
	{
		 get { } //Length: 0
	}

	public bool get_IsUsable() { }

	public void Submit(BugReport report, Action<BugReportSubmitResult> onComplete, IProgress<Single> progress) { }

}

