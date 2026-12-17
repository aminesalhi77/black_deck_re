using System.Diagnostics;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http;

public class HttpClient : HttpMessageInvoker
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSendAsyncWorker_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HttpResponseMessage> _003C_003Et__builder;

		public HttpClient _003C_003E4__this;

		public CancellationToken cancellationToken;

		public HttpRequestMessage request;

		public HttpCompletionOption completionOption;

		private CancellationTokenSource _003Clcts_003E5__2;

		private HttpResponseMessage _003Cresponse_003E5__3;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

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

	private static readonly TimeSpan TimeoutDefault;

	private Uri base_address;

	private CancellationTokenSource cts;

	private bool disposed;

	private HttpRequestHeaders headers;

	private long buffer_size;

	private TimeSpan timeout;

	public Uri BaseAddress
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public HttpRequestHeaders DefaultRequestHeaders => null;

	public long MaxResponseContentBufferSize => 0L;

	public TimeSpan Timeout
	{
		set
		{
		}
	}

	public HttpClient(HttpMessageHandler handler)
		: base(null, disposeHandler: false)
	{
	}

	public HttpClient(HttpMessageHandler handler, bool disposeHandler)
		: base(null, disposeHandler: false)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public Task<HttpResponseMessage> GetAsync(string requestUri)
	{
		return null;
	}

	public Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)
	{
		return null;
	}

	public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
	{
		return null;
	}

	public override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}

	public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSendAsyncWorker_003Ed__47))]
	private Task<HttpResponseMessage> SendAsyncWorker(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken)
	{
		return null;
	}
}
