namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
public class BugReportSheetController : SRMonoBehaviourEx
{
	[CompilerGenerated]
	private sealed class <SubmitCo>d__18 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public BugReportSheetController <>4__this; //Field offset: 0x20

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
		public <SubmitCo>d__18(int <>1__state) { }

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

	[RequiredField]
	public GameObject ButtonContainer; //Field offset: 0x30
	[RequiredField]
	public Text ButtonText; //Field offset: 0x38
	[RequiredField]
	public Button CancelButton; //Field offset: 0x40
	public Action CancelPressed; //Field offset: 0x48
	[RequiredField]
	public InputField DescriptionField; //Field offset: 0x50
	[RequiredField]
	public InputField EmailField; //Field offset: 0x58
	[RequiredField]
	public Slider ProgressBar; //Field offset: 0x60
	[RequiredField]
	public Text ResultMessageText; //Field offset: 0x68
	public Action ScreenshotComplete; //Field offset: 0x70
	[RequiredField]
	public Button SubmitButton; //Field offset: 0x78
	public Action<Boolean, String> SubmitComplete; //Field offset: 0x80
	public Action TakingScreenshot; //Field offset: 0x88

	public bool IsCancelButtonEnabled
	{
		 get { } //Length: 40
		 set { } //Length: 48
	}

	public BugReportSheetController() { }

	public void Cancel() { }

	protected void ClearErrorMessage() { }

	protected void ClearForm() { }

	public bool get_IsCancelButtonEnabled() { }

	private string GetDefaultEmailFieldContents() { }

	private void OnBugReportComplete(bool didSucceed, string errorMessage) { }

	private void OnBugReportProgress(float progress) { }

	public void set_IsCancelButtonEnabled(bool value) { }

	private void SetDefaultEmailFieldContents(string value) { }

	protected void SetFormEnabled(bool e) { }

	protected void SetLoadingSpinnerVisible(bool visible) { }

	protected void ShowErrorMessage(string userMessage, string serverMessage = null) { }

	protected virtual void Start() { }

	public void Submit() { }

	[IteratorStateMachine(typeof(<SubmitCo>d__18))]
	private IEnumerator SubmitCo() { }

}

