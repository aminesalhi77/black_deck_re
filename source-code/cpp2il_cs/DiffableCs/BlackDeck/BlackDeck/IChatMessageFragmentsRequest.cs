namespace BlackDeck;

public interface IChatMessageFragmentsRequest : IChatMessage, IBaseChatMessage
{

	[Nullable(1)]
	public NetworkChatMessageContentFragmentRequest ContentFragmentRequest
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public bool IsDonationLimit
	{
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public NetworkChatMessageContentFragmentRequest get_ContentFragmentRequest() { }

	public bool get_IsDonationLimit() { }

}

