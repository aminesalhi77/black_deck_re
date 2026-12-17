using System;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Grpc.Core;

namespace Grpc.Net.Client.Internal.Retry;

internal sealed class RetryCall<TRequest, TResponse> : RetryCallBase<TRequest, TResponse> where TRequest : class where TResponse : class
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartRetry_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public RetryCall<TRequest, TResponse> _003C_003E4__this;

		public Action<GrpcCall<TRequest, TResponse>> startCallFunc;

		private object _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private GrpcCall<TRequest, TResponse> _003CcurrentCall_003E5__4;

		private HttpResponseMessage _003ChttpResponse_003E5__5;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<Status>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly RetryPolicyInfo _retryPolicy;

	private int _nextRetryDelayMilliseconds;

	private GrpcCall<TRequest, TResponse>? _activeCall;

	public RetryCall(RetryPolicyInfo retryPolicy, GrpcChannel channel, Method<TRequest, TResponse> method, CallOptions options)
		: base((GrpcChannel)null, (Method<TRequest, TResponse>)null, default(CallOptions), (string)null, 0)
	{
	}

	private int CalculateNextRetryDelay()
	{
		return 0;
	}

	private CommitReason? EvaluateRetry(Status status, int? retryPushbackMilliseconds)
	{
		return null;
	}

	[AsyncStateMachine(typeof(RetryCall<, >._003CStartRetry_003Ed__7))]
	private Task StartRetry(Action<GrpcCall<TRequest, TResponse>> startCallFunc)
	{
		return null;
	}

	private bool IsSuccessfulStreamingCall(Status responseStatus)
	{
		return false;
	}

	protected override void OnCommitCall(IGrpcCall<TRequest, TResponse> call)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	protected override void StartCore(Action<GrpcCall<TRequest, TResponse>> startCallFunc)
	{
	}
}
