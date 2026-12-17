using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Grpc.Core;
using Grpc.Shared;
using Microsoft.Extensions.Logging;

namespace Grpc.Net.Client.Internal;

internal sealed class GrpcCall<TRequest, TResponse> : GrpcCall, IGrpcCall<TRequest, TResponse>, IDisposable, IEnumerable<KeyValuePair<string, object>>, IEnumerable where TRequest : class where TResponse : class
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetResponseHeadersCoreAsync_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<Metadata> _003C_003Et__builder;

		public GrpcCall<TRequest, TResponse> _003C_003E4__this;

		private HttpResponseMessage _003ChttpResponse_003E5__2;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CReadCredentials_003Ed__90 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public GrpcCall<TRequest, TResponse> _003C_003E4__this;

		public HttpRequestMessage request;

		private DefaultCallCredentialsConfigurator _003Cconfigurator_003E5__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private List<CallCredentials>.Enumerator _003C_003E7__wrap2;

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
	private struct _003CReadMessageAsync_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncValueTaskMethodBuilder<TResponse> _003C_003Et__builder;

		public Stream responseStream;

		public GrpcCall<TRequest, TResponse> _003C_003E4__this;

		public string grpcEncoding;

		public bool singleMessage;

		public CancellationToken cancellationToken;

		private ConfiguredValueTaskAwaitable<TResponse?>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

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
	private struct _003CRunCall_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public GrpcCall<TRequest, TResponse> _003C_003E4__this;

		public HttpRequestMessage request;

		public TimeSpan? timeout;

		private IDisposable _003C_003E7__wrap1;

		private bool _003CdiagnosticSourceEnabled_003E5__3;

		private Activity _003Cactivity_003E5__4;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter _003C_003Eu__3;

		private ConfiguredValueTaskAwaitable<TResponse?>.ConfiguredValueTaskAwaiter _003C_003Eu__4;

		private ConfiguredTaskAwaitable<Status>.ConfiguredTaskAwaiter _003C_003Eu__5;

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

	private readonly CancellationTokenSource _callCts;

	private readonly TaskCompletionSource<HttpResponseMessage> _httpResponseTcs;

	private readonly TaskCompletionSource<Status> _callTcs;

	private readonly GrpcMethodInfo _grpcMethodInfo;

	private readonly int _attemptCount;

	private Task<Metadata>? _responseHeadersTask;

	private Timer? _deadlineTimer;

	private DateTime _deadline;

	private CancellationTokenRegistration? _ctsRegistration;

	private TaskCompletionSource<TResponse>? _responseTcs;

	private TRequest? _request;

	internal Task<HttpResponseMessage> HttpResponseTask => null;

	public bool Disposed { get; private set; }

	public Method<TRequest, TResponse> Method { get; }

	public int MessagesWritten { get; private set; }

	public int MessagesRead { get; private set; }

	public HttpContentClientStreamWriter<TRequest, TResponse>? ClientStreamWriter { get; }

	public HttpContentClientStreamReader<TRequest, TResponse>? ClientStreamReader { get; }

	public override Task<Status> CallTask => null;

	public override CancellationToken CancellationToken => default;

	public override Type RequestType => null;

	public object? CallWrapper { set; }

	public GrpcCall(Method<TRequest, TResponse> method, GrpcMethodInfo grpcMethodInfo, CallOptions options, GrpcChannel channel, int attemptCount, bool forceAsyncHttpResponse)
		: base(default, null)
	{
	}

	private void ValidateDeadline(DateTime? deadline)
	{
	}

	public void StartUnary(TRequest request)
	{
	}

	private HttpContent CreatePushUnaryContent(TRequest request)
	{
		return null;
	}

	internal void StartUnaryCore(HttpContent content)
	{
	}

	public void Dispose()
	{
	}

	private void Cleanup(Status status)
	{
	}

	private void FinishResponseAndCleanUp(Status status)
	{
	}

	public Task<Metadata> GetResponseHeadersAsync()
	{
		return null;
	}

	[AsyncStateMachine(typeof(GrpcCall<, >._003CGetResponseHeadersCoreAsync_003Ed__72))]
	private Task<Metadata> GetResponseHeadersCoreAsync()
	{
		return null;
	}

	public Status GetStatus()
	{
		return default;
	}

	public Task<TResponse> GetResponseAsync()
	{
		return null;
	}

	public Metadata GetTrailers()
	{
		return null;
	}

	private void SetMessageContent(HttpContent content, HttpRequestMessage message)
	{
	}

	private CancellationTokenRegistration RegisterCancellation(CancellationToken cancellationToken)
	{
		return default;
	}

	private void CancelCallFromCancellationToken(CancellationToken cancellationToken)
	{
	}

	private void CancelCall(Status status)
	{
	}

	internal IDisposable? StartScope()
	{
		return null;
	}

	[AsyncStateMachine(typeof(GrpcCall<, >._003CRunCall_003Ed__82))]
	private Task RunCall(HttpRequestMessage request, TimeSpan? timeout)
	{
		return null;
	}

	private bool IsCancellationOrDeadlineException(Exception ex)
	{
		return false;
	}

	internal bool ResolveException(string summary, Exception ex, [NotNull] out Status? status, out Exception resolvedException)
	{
		status = null;
		resolvedException = null;
		return false;
	}

	public Exception EnsureUserCancellationTokenReported(Exception ex, CancellationToken cancellationToken)
	{
		return null;
	}

	private void SetFailedResult(Status status)
	{
	}

	private (bool, Activity) InitializeCall(HttpRequestMessage request, TimeSpan? timeout)
	{
		return default;
	}

	private bool FinishCall(HttpRequestMessage request, bool diagnosticSourceEnabled, Activity? activity, Status status)
	{
		return false;
	}

	private bool IsDeadlineExceededUnsynchronized()
	{
		return false;
	}

	[AsyncStateMachine(typeof(GrpcCall<, >._003CReadCredentials_003Ed__90))]
	private Task ReadCredentials(HttpRequestMessage request)
	{
		return null;
	}

	private HttpRequestMessage CreateHttpRequestMessage(TimeSpan? timeout)
	{
		return null;
	}

	private TimeSpan? GetTimeout()
	{
		return null;
	}

	private void DeadlineExceededCallback(object? state)
	{
	}

	private void DeadlineExceeded()
	{
	}

	internal Task WriteMessageAsync(Stream stream, ReadOnlyMemory<byte> message, CancellationToken cancellationToken)
	{
		return null;
	}

	internal Task WriteMessageAsync(Stream stream, TRequest message, CallOptions callOptions)
	{
		return null;
	}

	[AsyncStateMachine(typeof(GrpcCall<, >._003CReadMessageAsync_003Ed__98))]
	internal ValueTask<TResponse> ReadMessageAsync(Stream responseStream, string grpcEncoding, bool singleMessage, CancellationToken cancellationToken)
	{
		return default;
	}

	private static void WriteDiagnosticEvent<TValue>(DiagnosticSource diagnosticSource, string name, TValue value) where TValue : notnull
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
internal abstract class GrpcCall
{
	protected internal sealed class ActivityStartData
	{
		public HttpRequestMessage Request { get; }

		internal ActivityStartData(HttpRequestMessage request)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}

	protected internal sealed class ActivityStopData
	{
		public HttpResponseMessage? Response { get; }

		public HttpRequestMessage Request { get; }

		internal ActivityStopData(HttpResponseMessage? response, HttpRequestMessage request)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}

	private GrpcCallSerializationContext? _serializationContext;

	private DefaultDeserializationContext? _deserializationContext;

	protected Metadata? Trailers { get; set; }

	public bool ResponseFinished { get; protected set; }

	public HttpResponseMessage? HttpResponse { get; protected set; }

	public GrpcCallSerializationContext SerializationContext => null;

	public DefaultDeserializationContext DeserializationContext => null;

	public CallOptions Options { get; }

	public ILogger Logger { get; }

	public GrpcChannel Channel { get; }

	public string? RequestGrpcEncoding { get; internal set; }

	public abstract Task<Status> CallTask { get; }

	public abstract CancellationToken CancellationToken { get; }

	public abstract Type RequestType { get; }

	protected GrpcCall(CallOptions options, GrpcChannel channel)
	{
	}

	public CancellationToken GetCanceledToken(CancellationToken methodCancellationToken)
	{
		return default;
	}

	internal RpcException CreateRpcException(Status status)
	{
		return null;
	}

	public Exception CreateFailureStatusException(Status status)
	{
		return null;
	}

	protected bool TryGetTrailers([NotNullWhen(true)] out Metadata? trailers)
	{
		trailers = null;
		return false;
	}

	internal static Status? ValidateHeaders(HttpResponseMessage httpResponse, out Metadata? trailers)
	{
		trailers = null;
		return null;
	}

	private static StatusCode MapHttpStatusToGrpcCode(HttpStatusCode httpStatusCode)
	{
		return StatusCode.OK;
	}
}
