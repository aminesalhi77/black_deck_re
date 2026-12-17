namespace BlackDeck;

[NullableContext(1)]
public interface IBaseChatMessage
{

	public long CreateTimeTicks
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public IApiChannelMessage Message
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public NetworkChatMessage MessageInfo
	{
		 get { } //Length: 0
	}

	public long get_CreateTimeTicks() { }

	[NullableContext(2)]
	public IApiChannelMessage get_Message() { }

	public NetworkChatMessage get_MessageInfo() { }

}

