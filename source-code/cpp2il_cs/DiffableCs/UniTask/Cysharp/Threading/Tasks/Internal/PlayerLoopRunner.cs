namespace Cysharp.Threading.Tasks.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PlayerLoopRunner
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Exception> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.ctor>b__9_0(Exception ex) { }

	}

	private readonly PlayerLoopTiming timing; //Field offset: 0x10
	private readonly object runningAndQueueLock; //Field offset: 0x18
	private readonly object arrayLock; //Field offset: 0x20
	private readonly Action<Exception> unhandledExceptionCallback; //Field offset: 0x28
	private int tail; //Field offset: 0x30
	private bool running; //Field offset: 0x34
	private IPlayerLoopItem[] loopItems; //Field offset: 0x38
	private MinimumQueue<IPlayerLoopItem> waitQueue; //Field offset: 0x40

	public PlayerLoopRunner(PlayerLoopTiming timing) { }

	public void AddAction(IPlayerLoopItem item) { }

	public void Run() { }

	[DebuggerHidden]
	private void RunCore() { }

}

