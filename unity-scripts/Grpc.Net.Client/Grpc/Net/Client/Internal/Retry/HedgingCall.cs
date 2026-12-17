using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Grpc.Core;

namespace Grpc.Net.Client.Internal.Retry;

internal sealed class HedgingCall<TRequest, TResponse> : RetryCallBase<TRequest, TResponse> where TRequest : class where TResponse : class
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCreateHedgingCalls_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public HedgingCall<TRequest, TResponse> _003C_003E4__this;

		public Action<GrpcCall<TRequest, TResponse>> startCallFunc;

		private TimeSpan _003ChedgingDelay_003E5__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CHedgingDelayAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public TimeSpan hedgingDelay;

		public HedgingCall<TRequest, TResponse> _003C_003E4__this;

		private ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartCall_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public HedgingCall<TRequest, TResponse> _003C_003E4__this;

		public Action<GrpcCall<TRequest, TResponse>> startCallFunc;

		private GrpcCall<TRequest, TResponse> _003Ccall_003E5__2;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private HttpResponseMessage _003ChttpResponse_003E5__5;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<Status>.ConfiguredTaskAwaiter _003C_003Eu__2;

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

	private readonly HedgingPolicyInfo _hedgingPolicy;

	private CancellationTokenSource? _hedgingDelayCts;

	private TaskCompletionSource<object?>? _delayInterruptTcs;

	private TimeSpan? _pushbackDelay;

	private TaskCompletionSource<bool>? _writeClientMessageTcs;

	internal List<IGrpcCall<TRequest, TResponse>> _activeCalls { get; }

	internal Task? CreateHedgingCallsTask { set; }

	public HedgingCall(HedgingPolicyInfo hedgingPolicy, GrpcChannel channel, Method<TRequest, TResponse> method, CallOptions options)
		: base((GrpcChannel)null, (Method<TRequest, TResponse>)null, default(CallOptions), (string)null, 0)
	{
	}

	[AsyncStateMachine(typeof(HedgingCall<, >._003CStartCall_003Ed__15))]
	private Task StartCall(Action<GrpcCall<TRequest, TResponse>> startCallFunc)
	{
		return null;
	}

	protected override void OnCommitCall(IGrpcCall<TRequest, TResponse> call)
	{
	}

	private void CleanUpUnsynchronized()
	{
	}

	protected override void StartCore(Action<GrpcCall<TRequest, TResponse>> startCallFunc)
	{
	}

	[AsyncStateMachine(typeof(HedgingCall<, >._003CCreateHedgingCalls_003Ed__19))]
	private Task CreateHedgingCalls(Action<GrpcCall<TRequest, TResponse>> startCallFunc)
	{
		return null;
	}

	[AsyncStateMachine(typeof(HedgingCall<, >._003CHedgingDelayAsync_003Ed__20))]
	private Task HedgingDelayAsync(TimeSpan hedgingDelay)
	{
		return null;
	}

	protected override void Dispose(bool disposing)
	{
	}

	protected override void OnCancellation()
	{
	}
}
