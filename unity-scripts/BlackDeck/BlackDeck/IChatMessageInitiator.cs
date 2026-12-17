namespace BlackDeck;

public interface IChatMessageInitiator : IBaseChatMessage
{
	NetworkChatMessageContentInitiator ContentInitiator { get; }
}
