namespace BlackDeck;

[NullableContext(1)]
public interface IChatMessageAnnouncement : IBaseChatMessage
{

	public NetworkChatMessageContentGuildAnnouncement ContentGuildAnnouncement
	{
		 get { } //Length: 0
	}

	public NetworkChatMessageContentGuildAnnouncement get_ContentGuildAnnouncement() { }

}

