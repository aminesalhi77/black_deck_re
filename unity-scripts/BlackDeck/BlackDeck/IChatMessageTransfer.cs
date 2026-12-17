namespace BlackDeck;

public interface IChatMessageTransfer : IBaseChatMessage
{
	NetworkChatMessageContentTransfer ContentTransfer { get; }
}
