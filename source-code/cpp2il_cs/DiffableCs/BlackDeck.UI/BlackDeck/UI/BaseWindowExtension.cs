namespace BlackDeck.UI;

[Extension]
public static class BaseWindowExtension
{
	[CompilerGenerated]
	private struct <AsyncWaitUntilInvisible>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		public IBaseWindow window; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[AsyncStateMachine(typeof(<AsyncWaitUntilInvisible>d__0))]
	[Extension]
	[NullableContext(1)]
	public static UniTask AsyncWaitUntilInvisible(IBaseWindow window, CancellationToken token) { }

}

