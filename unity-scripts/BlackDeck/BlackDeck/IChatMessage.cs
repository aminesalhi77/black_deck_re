namespace BlackDeck;

public interface IChatMessage : IBaseChatMessage
{
	NetworkUserInfo UserInfo { get; }
}
