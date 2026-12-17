namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class PollingNetworkStatusListener : INetworkStatusListener
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Int32, Int32> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <.ctor>b__5_0(int x) { }

	}

	[CompilerGenerated]
	private struct <WaitForNetworkOnlineAsync>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PollingNetworkStatusListener <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Boolean> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private readonly SentryOptions _options; //Field offset: 0x10
	[Nullable(2)]
	private readonly IPing _testPing; //Field offset: 0x18
	internal int _delayInMilliseconds; //Field offset: 0x20
	private readonly int _maxDelayInMilliseconds; //Field offset: 0x24
	private readonly Func<Int32, Int32> _backoffFunction; //Field offset: 0x28
	private bool _online; //Field offset: 0x30

	private Lazy<IPing> LazyPing
	{
		private get { } //Length: 196
	}

	public override bool Online
	{
		 get { } //Length: 24
		 set { } //Length: 36
	}

	private IPing Ping
	{
		private get { } //Length: 84
	}

	public PollingNetworkStatusListener(SentryOptions options, int initialDelayInMilliseconds = 500, int maxDelayInMilliseconds = 32000, Func<Int32, Int32> backoffFunction = null) { }

	[CompilerGenerated]
	private IPing <get_LazyPing>b__8_0() { }

	private Lazy<IPing> get_LazyPing() { }

	public override bool get_Online() { }

	private IPing get_Ping() { }

	public void set_Online(bool value) { }

	[AsyncStateMachine(typeof(<WaitForNetworkOnlineAsync>d__15))]
	public override Task WaitForNetworkOnlineAsync(CancellationToken cancellationToken = null) { }

}

