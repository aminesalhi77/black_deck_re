namespace BlackDeck;

public interface IChatMessageJoinRequest : IChatMessage, IBaseChatMessage
{

	[Nullable(1)]
	public NetworkChatMessageContentJoinRequest ContentJoinRequest
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public NetworkChatMessageContentJoinRequest get_ContentJoinRequest() { }

}

