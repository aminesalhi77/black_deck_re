namespace SRDebugger.Services.Implementation;

[Nullable(0)]
[NullableContext(1)]
[Service(typeof(IBugReportService))]
internal class BugReportApiService : IBugReportService
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public BugReportCompleteCallback completeHandler; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal void <SendBugReport>b__0(BugReportSubmitResult result) { }

	}

	private IBugReporterHandler _handler; //Field offset: 0x10

	public override bool IsUsable
	{
		 get { } //Length: 172
	}

	public BugReportApiService() { }

	public override bool get_IsUsable() { }

	public override void SendBugReport(BugReport report, BugReportCompleteCallback completeHandler, IProgress<Single> progress = null) { }

	public override void SetHandler(IBugReporterHandler handler) { }

}

