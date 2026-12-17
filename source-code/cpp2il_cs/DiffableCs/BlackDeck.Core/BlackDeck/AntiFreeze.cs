namespace BlackDeck;

public sealed class AntiFreeze : MonoBehaviour
{
	[CompilerGenerated]
	private struct <Check>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float MaxTime = 0.125; //Field offset: 0x0
	[Nullable(2)]
	private static AntiFreeze _instance; //Field offset: 0x0
	private static float _time; //Field offset: 0x8

	public AntiFreeze() { }

	[AsyncStateMachine(typeof(<Check>d__3))]
	public static UniTask Check(CancellationToken cancellationToken) { }

	private void Update() { }

}

