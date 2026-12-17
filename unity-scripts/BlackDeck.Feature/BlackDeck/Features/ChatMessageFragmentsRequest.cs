using Nakama;

namespace BlackDeck.Features;

public class ChatMessageFragmentsRequest : ChatMessage, IChatMessageFragmentsRequest, IChatMessage, IBaseChatMessage
{
	private NetworkChatMessageContentFragmentRequest _contentFragmentRequest;

	public bool IsDonationLimit { get; private set; }

	public NetworkChatMessageContentFragmentRequest ContentFragmentRequest => null;

	public ChatMessageFragmentsRequest(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkUserInfo userInfo, NetworkChatMessageContentFragmentRequest contentFragmentsRequest)
		: base(null, null, null)
	{
	}

	public override void UpdateMessage(IApiChannelMessage newMessage)
	{
	}

	public override bool IsNeedRemoveMessageAfterUpdate()
	{
		return false;
	}

	private void UpdateDonationLimit()
	{
	}
}
