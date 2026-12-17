namespace Grpc.Net.Client.Internal.Retry;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class RetryCall : RetryCallBase<TRequest, TResponse>
{
	[CompilerGenerated]
	private struct <StartRetry>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public RetryCall<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public Action<GrpcCall`2<TRequest, TResponse>> startCallFunc; //Field offset: 0x0
		[Nullable(0)]
		private object <>7__wrap1; //Field offset: 0x0
		private int <>7__wrap2; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private GrpcCall<TRequest, TResponse> <currentCall>5__4; //Field offset: 0x0
		[Nullable(0)]
		private HttpResponseMessage <httpResponse>5__5; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Status> <>u__2; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__3; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly RetryPolicyInfo _retryPolicy; //Field offset: 0x0
	private int _nextRetryDelayMilliseconds; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private GrpcCall<TRequest, TResponse> _activeCall; //Field offset: 0x0

	public RetryCall`2(RetryPolicyInfo retryPolicy, GrpcChannel channel, Method<TRequest, TResponse> method, CallOptions options) { }

	private int CalculateNextRetryDelay() { }

	protected virtual void Dispose(bool disposing) { }

	private Nullable<CommitReason> EvaluateRetry(Status status, Nullable<Int32> retryPushbackMilliseconds) { }

	private bool IsSuccessfulStreamingCall(Status responseStatus) { }

	protected virtual void OnCommitCall(IGrpcCall<TRequest, TResponse> call) { }

	protected virtual void StartCore(Action<GrpcCall`2<TRequest, TResponse>> startCallFunc) { }

	[AsyncStateMachine(typeof(<StartRetry>d__7))]
	private Task StartRetry(Action<GrpcCall`2<TRequest, TResponse>> startCallFunc) { }

}

