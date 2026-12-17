namespace BlackDeck.UI;

public class AutoCloseInfoPopUp : InfoPopUp
{
	[CompilerGenerated]
	private struct <CloseTimer>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		public AutoCloseInfoPopUp <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private bool _isHide; //Field offset: 0x1B2

	public AutoCloseInfoPopUp() { }

	protected virtual void AfterOpen() { }

	[AsyncStateMachine(typeof(<CloseTimer>d__2))]
	private UniTaskVoid CloseTimer(CancellationToken token) { }

	public virtual void Hide(bool animated = true) { }

}

