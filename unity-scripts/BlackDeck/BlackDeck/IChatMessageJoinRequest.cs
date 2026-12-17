namespace BlackDeck;

public interface IChatMessageJoinRequest : IChatMessage, IBaseChatMessage
{
	NetworkChatMessageContentJoinRequest ContentJoinRequest { get; }
}
