namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureGuildChat : IFeature
{

	public event Action OnLastReadMessageChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnMessagesChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnUsersChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnWorkChatChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsWorkChat
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IBaseChatMessage> Messages
	{
		 get { } //Length: 0
	}

	public CancellationToken Token
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, IUserPresence> Users
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnLastReadMessageChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnMessagesChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnUsersChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnWorkChatChanged(Action value) { }

	public void CheckGuildFragments(NetworkGuildData validationData) { }

	public bool get_IsWorkChat() { }

	public IReadOnlyList<IBaseChatMessage> get_Messages() { }

	public CancellationToken get_Token() { }

	public IReadOnlyDictionary<String, IUserPresence> get_Users() { }

	public int GetFragmentRequestsCount(IBaseChatMessage visibleElement, bool isUp) { }

	public int GetJoinRequestCount() { }

	public UniTask<NetworkResultListChannelMessages> GetMessagesAsync(bool isNext, bool isSetDirty, CancellationToken token) { }

	public int GetNewCount(string lastReadMessageId) { }

	public string GetNextCursor() { }

	public string GetPrevCursor() { }

	public bool IsAutoLoadNext() { }

	public bool IsAutoLoadPrev() { }

	[CompilerGenerated]
	public void remove_OnLastReadMessageChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnMessagesChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnUsersChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnWorkChatChanged(Action value) { }

	public bool SaveLastReadMessage(string lastReadMessageId, ref long lastReadMessageCreateTime) { }

	public void TransitionToNewMessages() { }

	public void TransitionToNewMessagesEnd() { }

	public IChatNewMessagesLabel UpdateNewMessagesLabel() { }

	public UniTask WriteTextMessage(string message, CancellationToken token) { }

}

