using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.WebSockets;

public sealed class ClientWebSocket : WebSocket
{
	private enum InternalState
	{
		Created = 0,
		Connecting = 1,
		Connected = 2,
		Disposed = 3
	}

	internal sealed class DefaultWebProxy : IWebProxy
	{
		public static DefaultWebProxy Instance { get; }

		public ICredentials Credentials
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Uri GetProxy(Uri destination)
		{
			return null;
		}

		public bool IsBypassed(Uri host)
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CConnectAsyncCore_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ClientWebSocket _003C_003E4__this;

		public Uri uri;

		public CancellationToken cancellationToken;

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

	private readonly ClientWebSocketOptions _options;

	private WebSocketHandle _innerWebSocket;

	private int _state;

	public override WebSocketState State => WebSocketState.None;

	public Task ConnectAsync(Uri uri, CancellationToken cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CConnectAsyncCore_003Ed__16))]
	private Task ConnectAsyncCore(Uri uri, CancellationToken cancellationToken)
	{
		return null;
	}

	public override Task SendAsync(ArraySegment<byte> buffer, WebSocketMessageType messageType, bool endOfMessage, CancellationToken cancellationToken)
	{
		return null;
	}

	public override Task<WebSocketReceiveResult> ReceiveAsync(ArraySegment<byte> buffer, CancellationToken cancellationToken)
	{
		return null;
	}

	public override Task CloseAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken)
	{
		return null;
	}

	public override Task CloseOutputAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken)
	{
		return null;
	}

	public override void Abort()
	{
	}

	public override void Dispose()
	{
	}

	private void ThrowIfNotConnected()
	{
	}
}
