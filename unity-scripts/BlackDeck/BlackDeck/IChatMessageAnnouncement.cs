namespace BlackDeck;

public interface IChatMessageAnnouncement : IBaseChatMessage
{
	NetworkChatMessageContentGuildAnnouncement ContentGuildAnnouncement { get; }
}
