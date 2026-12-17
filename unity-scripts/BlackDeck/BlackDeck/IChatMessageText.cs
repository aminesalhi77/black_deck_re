namespace BlackDeck;

public interface IChatMessageText : IChatMessage, IBaseChatMessage
{
	string MessageText { get; }
}
