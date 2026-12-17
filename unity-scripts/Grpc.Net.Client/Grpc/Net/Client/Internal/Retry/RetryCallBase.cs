using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Grpc.Core;
using Microsoft.Extensions.Logging;

namespace Grpc.Net.Client.Internal.Retry;

internal abstract class RetryCallBase<TRequest, TResponse> : IGrpcCall<TRequest, TResponse>, IDisposable, IEnumerable<KeyValuePair<string, object>>, IEnumerable where TRequest : class where TResponse : class
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetResponseCoreAsync_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<TResponse> _003C_003Et__builder;

		public RetryCallBase<TRequest, TResponse> _003C_003E4__this;

		private ConfiguredTaskAwaitable<IGrpcCall<TRequest, TResponse>>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<TResponse>.ConfiguredTaskAwaiter _003C_003Eu__2;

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
	private struct _003CGetResponseHeadersCoreAsync_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<Metadata> _003C_003Et__builder;

		public RetryCallBase<TRequest, TResponse> _003C_003E4__this;

		private ConfiguredTaskAwaitable<IGrpcCall<TRequest, TResponse>>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<Metadata>.ConfiguredTaskAwaiter _003C_003Eu__2;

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
	private struct _003CWriteNewMessage_003Ed__101 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public RetryCallBase<TRequest, TResponse> _003C_003E4__this;

		public GrpcCall<TRequest, TResponse> call;

		public CallOptions callOptions;

		public TRequest message;

		public Stream writeStream;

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

	private readonly TaskCompletionSource<IGrpcCall<TRequest, TResponse>> _commitedCallTcs;

	private Task<TResponse>? _responseTask;

	private Task<Metadata>? _responseHeadersTask;

	private TRequest? _request;

	private bool _commitStarted;

	internal CancellationTokenRegistration? _ctsRegistration;

	protected object Lock { get; }

	protected ILogger Logger { get; }

	protected Method<TRequest, TResponse> Method { get; }

	protected CallOptions Options { get; }

	protected int MaxRetryAttempts { get; }

	protected CancellationTokenSource CancellationTokenSource { get; }

	protected TaskCompletionSource<IGrpcCall<TRequest, TResponse>?>? NewActiveCallTcs { get; set; }

	public GrpcChannel Channel { get; }

	public Task<IGrpcCall<TRequest, TResponse>> CommitedCallTask => null;

	public int MessagesWritten { get; private set; }

	public bool Disposed { get; private set; }

	public object? CallWrapper { get; set; }

	public int MessagesRead => 0;

	protected int AttemptCount { get; private set; }

	protected List<ReadOnlyMemory<byte>> BufferedMessages { get; }

	protected long CurrentCallBufferSize { get; set; }

	protected bool BufferedCurrentMessage { get; set; }

	protected RetryCallBase(GrpcChannel channel, Method<TRequest, TResponse> method, CallOptions options, string loggerName, int retryAttempts)
	{
	}

	public Task<TResponse> GetResponseAsync()
	{
		return null;
	}

	[AsyncStateMachine(typeof(RetryCallBase<, >._003CGetResponseCoreAsync_003Ed__80))]
	private Task<TResponse> GetResponseCoreAsync()
	{
		return null;
	}

	public Task<Metadata> GetResponseHeadersAsync()
	{
		return null;
	}

	[AsyncStateMachine(typeof(RetryCallBase<, >._003CGetResponseHeadersCoreAsync_003Ed__82))]
	private Task<Metadata> GetResponseHeadersCoreAsync()
	{
		return null;
	}

	public Status GetStatus()
	{
		return default;
	}

	public Metadata GetTrailers()
	{
		return null;
	}

	public void Dispose()
	{
	}

	public void StartUnary(TRequest request)
	{
	}

	private HttpContent CreatePushUnaryContent(TRequest request, GrpcCall<TRequest, TResponse> call)
	{
		return null;
	}

	protected abstract void StartCore(Action<GrpcCall<TRequest, TResponse>> startCallFunc);

	protected CancellationTokenRegistration RegisterRetryCancellationToken(CancellationToken cancellationToken)
	{
		return default;
	}

	protected bool IsDeadlineExceeded()
	{
		return false;
	}

	protected int? GetRetryPushback(HttpResponseMessage? httpResponse)
	{
		return null;
	}

	protected byte[] SerializePayload(GrpcCall<TRequest, TResponse> call, CallOptions callOptions, TRequest request)
	{
		return null;
	}

	[AsyncStateMachine(typeof(RetryCallBase<, >._003CWriteNewMessage_003Ed__101))]
	protected Task WriteNewMessage(GrpcCall<TRequest, TResponse> call, Stream writeStream, CallOptions callOptions, TRequest message)
	{
		return null;
	}

	protected void CommitCall(IGrpcCall<TRequest, TResponse> call, CommitReason commitReason)
	{
	}

	protected abstract void OnCommitCall(IGrpcCall<TRequest, TResponse> call);

	protected bool HasClientStream()
	{
		return false;
	}

	protected bool HasResponseStream()
	{
		return false;
	}

	protected void SetNewActiveCallUnsynchronized(IGrpcCall<TRequest, TResponse> call)
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	protected void Cleanup(bool observeExceptions)
	{
	}

	internal bool TryAddToRetryBuffer(ReadOnlyMemory<byte> message)
	{
		return false;
	}

	internal void ClearRetryBuffer()
	{
	}

	protected StatusGrpcCall<TRequest, TResponse> CreateStatusCall(Status status)
	{
		return null;
	}

	protected void HandleUnexpectedError(Exception ex)
	{
	}

	protected void OnStartingAttempt()
	{
	}

	protected virtual void OnCancellation()
	{
	}

	protected bool IsRetryThrottlingActive()
	{
		return false;
	}

	protected void RetryAttemptCallSuccess()
	{
	}

	protected void RetryAttemptCallFailure()
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		return null;
	}
}
