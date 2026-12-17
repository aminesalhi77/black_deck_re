namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AutoGrindingStateWindow : BaseWindow
{
	[CompilerGenerated]
	private struct <TryStartGrinding>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AutoGrindingStateWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Int32> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitTimer>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AutoGrindingStateWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public const string Localization = "Windows.AutoGrinding.Status."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TMP_Text infoText; //Field offset: 0x118
	[SerializeField]
	private TMP_Text winsText; //Field offset: 0x120
	[SerializeField]
	private TMP_Text losesText; //Field offset: 0x128
	[SerializeField]
	private TMP_Text timerText; //Field offset: 0x130
	[SerializeField]
	[Space]
	private SwapStateButton button; //Field offset: 0x138
	[SerializeField]
	private string winsLosesFormat; //Field offset: 0x140
	private IFeatureAutoGrinding _featureAutoGrinding; //Field offset: 0x148
	private bool _isOpen; //Field offset: 0x150
	private int _continueTime; //Field offset: 0x154

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public AutoGrindingStateWindow() { }

	public virtual WindowType get_WindowType() { }

	public void OnButtonClick() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<TryStartGrinding>d__18))]
	private UniTaskVoid TryStartGrinding(CancellationToken token) { }

	private void UpdateTimer() { }

	[AsyncStateMachine(typeof(<WaitTimer>d__16))]
	private UniTaskVoid WaitTimer(CancellationToken token) { }

}

