namespace SRDebugger.Services.Implementation;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
[Service(typeof(BugReportPopoverService))]
public class BugReportPopoverService : SRServiceBase<BugReportPopoverService>
{
	[CompilerGenerated]
	private sealed class <OpenCo>d__7 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		public bool takeScreenshot; //Field offset: 0x20
		[Nullable(0)]
		public BugReportPopoverService <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public string descriptionText; //Field offset: 0x30

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <OpenCo>d__7(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private BugReportCompleteCallback _callback; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38
	private BugReportPopoverRoot _popover; //Field offset: 0x40
	private BugReportSheetController _sheet; //Field offset: 0x48

	public bool IsShowingPopover
	{
		 get { } //Length: 8
	}

	public BugReportPopoverService() { }

	protected virtual void Awake() { }

	private void CancelPressed() { }

	public bool get_IsShowingPopover() { }

	private void Load() { }

	private void OnComplete(bool success, string errorMessage, bool close) { }

	[IteratorStateMachine(typeof(<OpenCo>d__7))]
	private IEnumerator OpenCo(bool takeScreenshot, string descriptionText) { }

	private void ScreenshotComplete() { }

	public void ShowBugReporter(BugReportCompleteCallback callback, bool takeScreenshotFirst = true, string descriptionText = null) { }

	private void SubmitComplete(bool didSucceed, string errorMessage) { }

	private void TakingScreenshot() { }

}

