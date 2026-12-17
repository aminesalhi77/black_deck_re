using System;

namespace SRDebugger.Internal;

internal class InternalBugReporterHandler : IBugReporterHandler
{
	public bool IsUsable => false;

	public void Submit(BugReport report, Action<BugReportSubmitResult> onComplete, IProgress<float> progress)
	{
	}
}
