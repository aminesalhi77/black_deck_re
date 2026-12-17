using System;
using System.Diagnostics;
using System.IO.Pipelines;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Cysharp.Net.Http;

internal class RequestContext : IDisposable
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRunReadRequestLoopAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public RequestContext _003C_003E4__this;

		public CancellationToken cancellationToken;

		private ConfiguredValueTaskAwaitable<ReadResult>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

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

	private readonly Pipe _pipe;

	private readonly CancellationTokenSource _cancellationTokenSource;

	private readonly int _requestSequence;

	private readonly object _handleLock;

	private readonly ManualResetEventSlim _fullyCompleted;

	private readonly bool _hasRequestContextHandleRef;

	private GCHandle _handle;

	private bool _handleReleased;

	internal YahaContextSafeHandle _ctxHandle;

	internal YahaRequestContextSafeHandle _requestContextHandle;

	private bool _requestBodyCompleted;

	private Task? _readRequestTask;

	private ResponseContext _response;

	public int RequestSequence => 0;

	public ResponseContext Response => null;

	public PipeWriter Writer => null;

	public IntPtr Handle => (IntPtr)0;

	internal RequestContext(YahaContextSafeHandle ctx, YahaRequestContextSafeHandle requestContext, HttpRequestMessage requestMessage, int requestSequence, PipeOptions? responsePipeOptions, CancellationToken cancellationToken)
	{
	}

	internal void Start(bool hasBody)
	{
	}

	public void Allocate()
	{
	}

	public void Release()
	{
	}

	public static RequestContext FromHandle(IntPtr handle)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CRunReadRequestLoopAsync_003Ed__26))]
	private Task RunReadRequestLoopAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	private void WriteBody(Span<byte> data)
	{
	}

	private bool TryWriteBody(Span<byte> data)
	{
		return false;
	}

	private void TryCompleteBody(Exception? exception = null)
	{
	}

	public bool TryAbort()
	{
		return false;
	}

	public void Complete()
	{
	}

	public void CompleteAsFailed(string errorMessage, uint h2ErrorCode)
	{
	}

	private void TryReleaseNativeHandles()
	{
	}

	public void Dispose()
	{
	}

	~RequestContext()
	{
	}

	private void Dispose(bool disposing)
	{
	}
}
