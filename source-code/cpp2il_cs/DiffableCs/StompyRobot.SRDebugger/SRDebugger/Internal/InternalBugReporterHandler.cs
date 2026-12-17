namespace SRDebugger.Internal;

internal class InternalBugReporterHandler : IBugReporterHandler
{

	public override bool IsUsable
	{
		 get { } //Length: 68
	}

	public InternalBugReporterHandler() { }

	public override bool get_IsUsable() { }

	[NullableContext(1)]
	public override void Submit(BugReport report, Action<BugReportSubmitResult> onComplete, IProgress<Single> progress) { }

}

