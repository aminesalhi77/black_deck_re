using System;
using System.Diagnostics;
using System.IO.Pipelines;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Cysharp.Net.Http;

internal class ResponseContext
{
	internal static class Http2ErrorCode
	{
		public static string ToName(uint code)
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetResponseAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HttpResponseMessage> _003C_003Et__builder;

		public ResponseContext _003C_003E4__this;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

	private readonly RequestContext _requestContext;

	private readonly Pipe _pipe;

	private readonly TaskCompletionSource<HttpResponseMessage> _responseTask;

	private readonly HttpResponseMessage _message;

	private readonly CancellationToken _cancellationToken;

	private readonly CancellationTokenRegistration _tokenRegistration;

	private readonly object _writeLock;

	private bool _completed;

	private Task<FlushResult>? _latestFlushTask;

	internal ResponseContext(HttpRequestMessage requestMessage, RequestContext requestContext, PipeOptions? pipeOptions, CancellationToken cancellationToken)
	{
	}

	public ValueTask<FlushResult> WriteAsync(ReadOnlySpan<byte> data)
	{
		return default;
	}

	public void SetHeader(ReadOnlySpan<byte> nameBytes, ReadOnlySpan<byte> valueBytes)
	{
	}

	internal void SetVersion(YahaHttpVersion version)
	{
	}

	public void SetTrailer(ReadOnlySpan<byte> nameBytes, ReadOnlySpan<byte> valueBytes)
	{
	}

	public void SetStatusCode(int statusCode)
	{
	}

	public void Complete()
	{
	}

	public void CompleteAsFailed(string errorMessage, uint h2ErrorCode)
	{
	}

	public void Cancel()
	{
	}

	[AsyncStateMachine(typeof(_003CGetResponseAsync_003Ed__18))]
	public Task<HttpResponseMessage> GetResponseAsync()
	{
		return null;
	}

	private void WaitForLatestFlush()
	{
	}
}
