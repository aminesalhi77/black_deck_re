using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Nakama;

namespace BlackDeck.Network;

public class NakamaRealtimeSubsystem : INetworkRealtimeSubsystem
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CConnectAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isLocksGuilds;

		public NakamaRealtimeSubsystem _003C_003E4__this;

		public CancellationToken token;

		public int tryNumber;

		private UniTask.Awaiter _003C_003Eu__1;

		private int _003CnextTryNumber_003E5__2;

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
	private struct _003CDisconnectAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NakamaRealtimeSubsystem _003C_003E4__this;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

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

	private readonly NetworkNakamaContext _context;

	private bool _isAnySetEnable;

	private bool _isEnable;

	private UniTask _connectTask;

	private UniTask _disconnectTask;

	public ISocket Socket { get; private set; }

	public bool IsConnected => false;

	public NakamaRealtimeSubsystem(NetworkNakamaContext context)
	{
	}

	private void EnsureSocketExists()
	{
	}

	private void CreateCallbacks()
	{
	}

	public void Dispose()
	{
	}

	public void SetEnable(bool isEnable, bool isLocksGuilds)
	{
	}

	public void Connect(bool isLocksGuilds)
	{
	}

	public void Disconnect()
	{
	}

	[AsyncStateMachine(typeof(_003CConnectAsync_003Ed__18))]
	private UniTask ConnectAsync(CancellationToken token, int tryNumber, bool isLocksGuilds)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CDisconnectAsync_003Ed__19))]
	private UniTask DisconnectAsync(CancellationToken token)
	{
		return default;
	}

	private void OnSocketConnected()
	{
	}

	private void OnSocketClosed()
	{
	}

	private void OnReceivedChannelMessage(IApiChannelMessage message)
	{
	}

	private void OnReceivedChannelPresence(IChannelPresenceEvent presence)
	{
	}

	private ISocket CreateSocket(bool alternativeWebSocket, int keepAlive, int sendTimeout, int maxMessageSize)
	{
		return null;
	}
}
