namespace BlackDeck;

public interface IChatMessageGuildEdit : IBaseChatMessage
{
	NetworkChatMessageContentGuildEdit ContentGuildEdit { get; }
}
