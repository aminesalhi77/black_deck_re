namespace Nakama;

public interface ISocket
{

	public event Action Closed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action Connected
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<IApiChannelMessage> ReceivedChannelMessage
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<IChannelPresenceEvent> ReceivedChannelPresence
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsConnected
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_Closed(Action value) { }

	[CompilerGenerated]
	public void add_Connected(Action value) { }

	[CompilerGenerated]
	public void add_ReceivedChannelMessage(Action<IApiChannelMessage> value) { }

	[CompilerGenerated]
	public void add_ReceivedChannelPresence(Action<IChannelPresenceEvent> value) { }

	public Task CloseAsync() { }

	public Task ConnectAsync(ISession session, bool appearOnline = false, int connectTimeout = 30, string langTag = "en") { }

	public bool get_IsConnected() { }

	public Task<IChannel> JoinChatAsync(string target, ChannelType type, bool persistence = false, bool hidden = false) { }

	[CompilerGenerated]
	public void remove_Closed(Action value) { }

	[CompilerGenerated]
	public void remove_Connected(Action value) { }

	[CompilerGenerated]
	public void remove_ReceivedChannelMessage(Action<IApiChannelMessage> value) { }

	[CompilerGenerated]
	public void remove_ReceivedChannelPresence(Action<IChannelPresenceEvent> value) { }

	public Task<IChannelMessageAck> WriteChatMessageAsync(string channelId, string content) { }

}

