using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.Network;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Nakama;

namespace BlackDeck.Features;

public class FeatureGuildChat : FeatureBase, IFeatureGuildChat, IFeature, IFeatureUpdate
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass65_0
	{
		public INetworkRealtimeSubsystem realtimeSubsystem;

		internal bool _003CStartChatInternalAsync_003Eb__0()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCheckToClearCursor_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IError error;

		public CancellationToken token;

		private UniTask<DataRequestGuildChatSetCursor>.Awaiter _003C_003Eu__1;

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
	private struct _003CGetMessagesAsync_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NetworkResultListChannelMessages> _003C_003Et__builder;

		public FeatureGuildChat _003C_003E4__this;

		public CancellationToken token;

		public bool isNext;

		public bool isSetDirty;

		private CancellationTokenSource _003CsourceManual_003E5__2;

		private CancellationTokenSource _003CsourceCombined_003E5__3;

		private UniTask<NetworkResultListChannelMessages>.Awaiter _003C_003Eu__1;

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
	private struct _003CGetMessagesInternalAsync_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NetworkResultListChannelMessages> _003C_003Et__builder;

		public FeatureGuildChat _003C_003E4__this;

		public bool isNext;

		public CancellationToken token;

		public bool isSetDirty;

		private bool _003CisUseNextCursor_003E5__2;

		private NetworkRequestBase2<NetworkResultListChannelMessages> _003CrequestMessages_003E5__3;

		private UniTask<NetworkRequestBase2<NetworkResultListChannelMessages>>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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
	private struct _003CRestart_003Ed__99 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildChat _003C_003E4__this;

		private CancellationToken _003Ctoken_003E5__2;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSaveLastReadMessageAsync_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildChat _003C_003E4__this;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultListChannelMessages>>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private UniTask<DataRequestGuildChatSetCursor>.Awaiter _003C_003Eu__3;

		private UniTask<DataRequestGuildChatSetLastReadMessage>.Awaiter _003C_003Eu__4;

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
	private struct _003CSaveLastReadMessageReplacedAsync_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildChat _003C_003E4__this;

		public CancellationToken token;

		private CancellationTokenSource _003CsourceManual_003E5__2;

		private CancellationTokenSource _003CsourceCombined_003E5__3;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartChatAsync_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildChat _003C_003E4__this;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartChatInternalAsync_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildChat _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass65_0 _003C_003E8__1;

		private NetworkResultListChannelMessages _003CrequestMessages_003E5__2;

		private UniTask<NetworkGuildInfo>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private UniTask<NetworkRequestBase2<NetworkResultJoinChat>>.Awaiter _003C_003Eu__3;

		private UniTask<NetworkResultListChannelMessages>.Awaiter _003C_003Eu__4;

		private UniTask<DataRequestGuildChatSetCursor>.Awaiter _003C_003Eu__5;

		private UniTask<NetworkRequestBase2<NetworkResultListChannelMessages>>.Awaiter _003C_003Eu__6;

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
	private struct _003CWriteTextMessage_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildChat _003C_003E4__this;

		public CancellationToken token;

		public string message;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__2;

		private UniTask<DataRequestGuildChatSetSentMessagesCount>.Awaiter _003C_003Eu__3;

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

	public const int ChatProtocol = 1;

	public const int ChatProtocolLegacy = -1;

	[CompilerGenerated]
	private Action m_OnWorkChatChanged;

	[CompilerGenerated]
	private Action m_OnMessagesChanged;

	[CompilerGenerated]
	private Action m_OnUsersChanged;

	[CompilerGenerated]
	private Action m_OnLastReadMessageChanged;

	private IFeatureGuilds _featureGuilds;

	private IFeatureTimer _featureTimer;

	private IFeatureArena _featureArena;

	private DataFeatureRank _dataFeatureRank;

	private INetworkBackendGuildsApi _backendGuildsApi;

	private bool _isWorkChat;

	private bool _isGetAllMessages;

	private bool _forward;

	private bool _isBackForwardOverride;

	private string _channelId;

	private readonly List<BaseChatMessage> _messages;

	private readonly List<BaseChatMessage> _onlyMessages;

	private readonly List<BaseChatMessage> _newMessages;

	private readonly List<BaseChatMessage> _oldMessages;

	private string _prevCursor;

	private string _nextCursor;

	private string _oldPrevCursor;

	private readonly Queue<INetworkEventReceivedChannelMessage> _eventReceivedChannelMessages;

	private bool _isDirtyMessages;

	private readonly Dictionary<string, IUserPresence> _users;

	private bool _isDirtyUsers;

	private bool _isCleaning;

	private ChatNewMessagesLabel _newMessagesLabel;

	private readonly List<CandidateNextChatCursor> _candidatesNextChatCursor;

	private readonly List<CandidateNextChatCursor> _newCandidatesNextChatCursor;

	private UniTask _startChatInternalAsync;

	private UniTask _saveLastReadMessageAsync;

	private int _lastReadMessageIndex;

	private string _lastReadMessageId;

	private long _lastReadMessageCreateTime;

	private NetworkResultListChannelMessages _newMessagesRequest;

	private CancellationTokenSource _connectTokenSourceManual;

	private CancellationTokenSource _connectTokenSourceCombined;

	private CancellationTokenSource _getMessagesSourceManual;

	private CancellationTokenSource _saveTokenSourceManual;

	public bool IsWorkChat => false;

	public CancellationToken Token => default;

	public IReadOnlyList<IBaseChatMessage> Messages => null;

	public IReadOnlyDictionary<string, IUserPresence> Users => null;

	public event Action OnWorkChatChanged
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

	public event Action OnMessagesChanged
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

	public event Action OnUsersChanged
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

	public event Action OnLastReadMessageChanged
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

	public string GetPrevCursor()
	{
		return null;
	}

	public string GetNextCursor()
	{
		return null;
	}

	public bool IsAutoLoadPrev()
	{
		return false;
	}

	public bool IsAutoLoadNext()
	{
		return false;
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public bool IsSupportGuilds()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CStartChatAsync_003Ed__64))]
	public UniTask StartChatAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CStartChatInternalAsync_003Ed__65))]
	private UniTask StartChatInternalAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCheckToClearCursor_003Ed__66))]
	public UniTask CheckToClearCursor(IError? error, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGetMessagesAsync_003Ed__67))]
	public UniTask<NetworkResultListChannelMessages> GetMessagesAsync(bool isNext, bool isSetDirty, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGetMessagesInternalAsync_003Ed__68))]
	private UniTask<NetworkResultListChannelMessages> GetMessagesInternalAsync(bool isNext, bool isSetDirty, CancellationToken token)
	{
		return default;
	}

	private void CheckMergeOldMessages()
	{
	}

	public IChatNewMessagesLabel UpdateNewMessagesLabel()
	{
		return null;
	}

	public bool SaveLastReadMessage(string lastReadMessageId, ref long lastReadMessageCreateTime)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CWriteTextMessage_003Ed__72))]
	public UniTask WriteTextMessage(string message, CancellationToken token)
	{
		return default;
	}

	public int GetNewCount(string lastReadMessageId)
	{
		return 0;
	}

	public void TransitionToNewMessages()
	{
	}

	public void TransitionToNewMessagesEnd()
	{
	}

	public int GetFragmentRequestsCount(IBaseChatMessage visibleElement, bool isUp)
	{
		return 0;
	}

	public void CheckGuildFragments(NetworkGuildData guildData)
	{
	}

	public int GetJoinRequestCount()
	{
		return 0;
	}

	public void OnUpdate(float deltaTime)
	{
	}

	private void OnSocketConnected()
	{
	}

	private void OnSocketClosed()
	{
	}

	private void Kill()
	{
	}

	private void Clear()
	{
	}

	private void OnReceivedChannelMessage(IEventBase eventBase)
	{
	}

	private void OnReceivedChannelPresence(IEventBase eventBase)
	{
	}

	private void AddUsers(IEnumerable<IUserPresence> users)
	{
	}

	private void UpdateMessage(int index, BaseChatMessage chatMessage, IApiChannelMessage message)
	{
	}

	private void UpdateJoinRequest(BaseChatMessage baseMessage, NetworkChatMessage messageInfo)
	{
	}

	private void RemoveMessage(int index, BaseChatMessage chatMessage)
	{
	}

	private void AddMessage(IApiChannelMessage message, int index = -1, bool isSetDirty = true, bool isMainList = true)
	{
	}

	private void AddMessageInLastCandidateNextChatCursor(List<CandidateNextChatCursor> candidates, IApiChannelMessage message)
	{
	}

	[AsyncStateMachine(typeof(_003CSaveLastReadMessageReplacedAsync_003Ed__92))]
	private UniTask SaveLastReadMessageReplacedAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSaveLastReadMessageAsync_003Ed__93))]
	private UniTask SaveLastReadMessageAsync(CancellationToken token)
	{
		return default;
	}

	private void CheckFragmentsHelp(BaseChatMessage message)
	{
	}

	private void OnRoleChanged(bool isPromoted)
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	private void UpdateUserInfo(NetworkUserInfo userInfo)
	{
	}

	private void UpdateUserInfo(List<BaseChatMessage> messages, NetworkUserInfo userInfo)
	{
	}

	[AsyncStateMachine(typeof(_003CRestart_003Ed__99))]
	private UniTask Restart()
	{
		return default;
	}
}
