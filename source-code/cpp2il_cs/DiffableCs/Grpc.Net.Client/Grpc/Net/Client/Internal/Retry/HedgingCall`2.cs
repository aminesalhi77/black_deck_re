namespace Grpc.Net.Client.Internal.Retry;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class HedgingCall : RetryCallBase<TRequest, TResponse>
{
	[CompilerGenerated]
	private struct <CreateHedgingCalls>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public HedgingCall<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public Action<GrpcCall`2<TRequest, TResponse>> startCallFunc; //Field offset: 0x0
		private TimeSpan <hedgingDelay>5__2; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HedgingDelayAsync>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public TimeSpan hedgingDelay; //Field offset: 0x0
		[Nullable(0)]
		public HedgingCall<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartCall>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public HedgingCall<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public Action<GrpcCall`2<TRequest, TResponse>> startCallFunc; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private GrpcCall<TRequest, TResponse> <call>5__2; //Field offset: 0x0
		[Nullable(0)]
		private object <>7__wrap2; //Field offset: 0x0
		private int <>7__wrap3; //Field offset: 0x0
		[Nullable(0)]
		private HttpResponseMessage <httpResponse>5__5; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Status> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly HedgingPolicyInfo _hedgingPolicy; //Field offset: 0x0
	[Nullable(2)]
	private CancellationTokenSource _hedgingDelayCts; //Field offset: 0x0
	[Nullable(2)]
	private TaskCompletionSource<Object> _delayInterruptTcs; //Field offset: 0x0
	private Nullable<TimeSpan> _pushbackDelay; //Field offset: 0x0
	[Nullable(2)]
	private TaskCompletionSource<Boolean> _writeClientMessageTcs; //Field offset: 0x0
	[CompilerGenerated]
	private readonly List<IGrpcCall`2<TRequest, TResponse>> <_activeCalls>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private Task <CreateHedgingCallsTask>k__BackingField; //Field offset: 0x0

	internal List<IGrpcCall`2<TRequest, TResponse>> _activeCalls
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	[Nullable(2)]
	internal Task CreateHedgingCallsTask
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 16
	}

	public HedgingCall`2(HedgingPolicyInfo hedgingPolicy, GrpcChannel channel, Method<TRequest, TResponse> method, CallOptions options) { }

	private void CleanUpUnsynchronized() { }

	[AsyncStateMachine(typeof(<CreateHedgingCalls>d__19))]
	private Task CreateHedgingCalls(Action<GrpcCall`2<TRequest, TResponse>> startCallFunc) { }

	protected virtual void Dispose(bool disposing) { }

	[CompilerGenerated]
	internal List<IGrpcCall`2<TRequest, TResponse>> get__activeCalls() { }

	[AsyncStateMachine(typeof(<HedgingDelayAsync>d__20))]
	private Task HedgingDelayAsync(TimeSpan hedgingDelay) { }

	protected virtual void OnCancellation() { }

	protected virtual void OnCommitCall(IGrpcCall<TRequest, TResponse> call) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_CreateHedgingCallsTask(Task value) { }

	[AsyncStateMachine(typeof(<StartCall>d__15))]
	private Task StartCall(Action<GrpcCall`2<TRequest, TResponse>> startCallFunc) { }

	protected virtual void StartCore(Action<GrpcCall`2<TRequest, TResponse>> startCallFunc) { }

}

