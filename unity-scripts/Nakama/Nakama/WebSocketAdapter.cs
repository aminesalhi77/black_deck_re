using System;
using System.Diagnostics;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Nakama.Ninja.WebSockets;

namespace Nakama;

public class WebSocketAdapter : ISocketAdapter
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCloseAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public WebSocketAdapter _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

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
	private struct _003CConnectAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public WebSocketAdapter _003C_003E4__this;

		public Uri uri;

		public int timeout;

		private ConfiguredTaskAwaitable<WebSocket>.ConfiguredTaskAwaiter _003C_003Eu__1;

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
	private struct _003CReceiveLoop_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken canceller;

		public WebSocketAdapter _003C_003E4__this;

		public WebSocket webSocket;

		private byte[] _003Cbuffer_003E5__2;

		private int _003CbufferReadCount_003E5__3;

		private ConfiguredTaskAwaitable<WebSocketReceiveResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

	[CompilerGenerated]
	private Action m_Connected;

	[CompilerGenerated]
	private Action m_Closed;

	[CompilerGenerated]
	private Action<Exception> m_ReceivedError;

	[CompilerGenerated]
	private Action<ArraySegment<byte>> m_Received;

	private readonly int _maxMessageReadSize;

	private readonly WebSocketClientOptions _options;

	private readonly TimeSpan _sendTimeoutSec;

	private CancellationTokenSource _cancellationSource;

	private WebSocket _webSocket;

	private Uri _uri;

	private readonly ILogger _logger;

	public bool IsConnected => false;

	public bool IsConnecting => false;

	public event Action Connected
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action Closed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<Exception> ReceivedError
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<ArraySegment<byte>> Received
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public WebSocketAdapter(WebSocketClientOptions options, int sendTimeoutSec, int maxMessageReadSize, ILogger logger)
	{
	}

	[AsyncStateMachine(typeof(_003CCloseAsync_003Ed__28))]
	public Task CloseAsync()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CConnectAsync_003Ed__29))]
	public Task ConnectAsync(Uri uri, int timeout)
	{
		return null;
	}

	public Task SendAsync(ArraySegment<byte> buffer, bool reliable = true, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CReceiveLoop_003Ed__32))]
	private Task ReceiveLoop(WebSocket webSocket, CancellationToken canceller)
	{
		return null;
	}
}
