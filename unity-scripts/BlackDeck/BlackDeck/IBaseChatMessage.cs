using Nakama;

namespace BlackDeck;

public interface IBaseChatMessage
{
	IApiChannelMessage? Message { get; }

	NetworkChatMessage MessageInfo { get; }

	long CreateTimeTicks { get; }
}
