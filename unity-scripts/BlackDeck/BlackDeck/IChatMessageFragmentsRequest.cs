namespace BlackDeck;

public interface IChatMessageFragmentsRequest : IChatMessage, IBaseChatMessage
{
	bool IsDonationLimit { get; }

	NetworkChatMessageContentFragmentRequest ContentFragmentRequest { get; }
}
