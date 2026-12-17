using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Nakama;

public class Socket : ISocket
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass122_0
	{
		public Socket _003C_003E4__this;

		public WebSocketMessageEnvelope envelope;

		public TaskCompletionSource<WebSocketMessageEnvelope> completer;

		internal void _003CSendAsync_003Eb__0()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CJoinChatAsync_003Ed__86 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IChannel> _003C_003Et__builder;

		public Socket _003C_003E4__this;

		public bool hidden;

		public bool persistence;

		public string target;

		public ChannelType type;

		private TaskAwaiter<WebSocketMessageEnvelope> _003C_003Eu__1;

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
	private struct _003CSendAsync_003Ed__122 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<WebSocketMessageEnvelope> _003C_003Et__builder;

		public Socket _003C_003E4__this;

		public WebSocketMessageEnvelope envelope;

		private _003C_003Ec__DisplayClass122_0 _003C_003E8__1;

		private TaskAwaiter _003C_003Eu__1;

		private TaskAwaiter<WebSocketMessageEnvelope> _003C_003Eu__2;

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
	private struct _003CWriteChatMessageAsync_003Ed__118 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IChannelMessageAck> _003C_003Et__builder;

		public Socket _003C_003E4__this;

		public string channelId;

		public string content;

		private TaskAwaiter<WebSocketMessageEnvelope> _003C_003Eu__1;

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

	private int _cid;

	[CompilerGenerated]
	private Action m_Closed;

	[CompilerGenerated]
	private Action m_Connected;

	[CompilerGenerated]
	private Action<IApiChannelMessage> m_ReceivedChannelMessage;

	[CompilerGenerated]
	private Action<IChannelPresenceEvent> m_ReceivedChannelPresence;

	[CompilerGenerated]
	private Action<Exception> ReceivedError;

	[CompilerGenerated]
	private Action<IMatchmakerMatched> ReceivedMatchmakerMatched;

	[CompilerGenerated]
	private Action<IMatchState> ReceivedMatchState;

	[CompilerGenerated]
	private Action<IMatchPresenceEvent> ReceivedMatchPresence;

	[CompilerGenerated]
	private Action<IApiNotification> ReceivedNotification;

	[CompilerGenerated]
	private Action<IStatusPresenceEvent> ReceivedStatusPresence;

	[CompilerGenerated]
	private Action<IStreamPresenceEvent> ReceivedStreamPresence;

	[CompilerGenerated]
	private Action<IStreamState> ReceivedStreamState;

	[CompilerGenerated]
	private Action<IParty> ReceivedParty;

	[CompilerGenerated]
	private Action<IPartyClose> ReceivedPartyClose;

	[CompilerGenerated]
	private Action<IPartyData> ReceivedPartyData;

	[CompilerGenerated]
	private Action<IPartyJoinRequest> ReceivedPartyJoinRequest;

	[CompilerGenerated]
	private Action<IPartyLeader> ReceivedPartyLeader;

	[CompilerGenerated]
	private Action<IPartyPresenceEvent> ReceivedPartyPresence;

	[CompilerGenerated]
	private Action<IPartyMatchmakerTicket> ReceivedPartyMatchmakerTicket;

	private readonly ISocketAdapter _adapter;

	private readonly Uri _baseUri;

	private readonly Dictionary<string, TaskCompletionSource<WebSocketMessageEnvelope>> _responses;

	private readonly TimeSpan _sendTimeoutSec;

	private readonly object _responsesLock;

	public bool IsConnected => false;

	public bool IsConnecting => false;

	public ILogger Logger { get; set; }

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

	public event Action<IApiChannelMessage> ReceivedChannelMessage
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

	public event Action<IChannelPresenceEvent> ReceivedChannelPresence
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

	public Socket(string scheme, string host, int port, ISocketAdapter adapter, int sendTimeoutSec = 10)
	{
	}

	public Task CloseAsync()
	{
		return null;
	}

	public Task ConnectAsync(ISession session, bool appearOnline = false, int connectTimeoutSec = 30, string langTag = "en")
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CJoinChatAsync_003Ed__86))]
	public Task<IChannel> JoinChatAsync(string target, ChannelType type, bool persistence = false, bool hidden = false)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CWriteChatMessageAsync_003Ed__118))]
	public Task<IChannelMessageAck> WriteChatMessageAsync(string channelId, string content)
	{
		return null;
	}

	public static ISocket From(IClient client, ISocketAdapter adapter)
	{
		return null;
	}

	private void ProcessMessage(ArraySegment<byte> buffer)
	{
	}

	[AsyncStateMachine(typeof(_003CSendAsync_003Ed__122))]
	private Task<WebSocketMessageEnvelope> SendAsync(WebSocketMessageEnvelope envelope)
	{
		return null;
	}
}
