namespace System.Threading.Tasks;

internal class RendezvousAwaitable : ICriticalNotifyCompletion
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TResult> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__20_0() { }

	}

	private static readonly Action s_completionSentinel; //Field offset: 0x0
	private Action _continuation; //Field offset: 0x0
	private ExceptionDispatchInfo _error; //Field offset: 0x0
	private TResult _result; //Field offset: 0x0
	[CompilerGenerated]
	private bool <RunContinuationsAsynchronously>k__BackingField; //Field offset: 0x0

	public bool IsCompleted
	{
		 get { } //Length: 28
	}

	public bool RunContinuationsAsynchronously
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	private static RendezvousAwaitable`1() { }

	public RendezvousAwaitable`1() { }

	public bool get_IsCompleted() { }

	[CompilerGenerated]
	public bool get_RunContinuationsAsynchronously() { }

	public RendezvousAwaitable<TResult> GetAwaiter() { }

	public TResult GetResult() { }

	private void NotifyAwaiter() { }

	public override void OnCompleted(Action continuation) { }

	[CompilerGenerated]
	public void set_RunContinuationsAsynchronously(bool value) { }

	public void SetResult(TResult result) { }

	public override void UnsafeOnCompleted(Action continuation) { }

}

