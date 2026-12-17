namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class ChatMessageFragmentsRequest : ChatMessage, IChatMessageFragmentsRequest, IChatMessage, IBaseChatMessage
{
	[CompilerGenerated]
	private bool <IsDonationLimit>k__BackingField; //Field offset: 0x30
	private NetworkChatMessageContentFragmentRequest _contentFragmentRequest; //Field offset: 0x38

	public override NetworkChatMessageContentFragmentRequest ContentFragmentRequest
	{
		 get { } //Length: 8
	}

	public private override bool IsDonationLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public ChatMessageFragmentsRequest(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkUserInfo userInfo, NetworkChatMessageContentFragmentRequest contentFragmentsRequest) { }

	public override NetworkChatMessageContentFragmentRequest get_ContentFragmentRequest() { }

	[CompilerGenerated]
	public override bool get_IsDonationLimit() { }

	public virtual bool IsNeedRemoveMessageAfterUpdate() { }

	[CompilerGenerated]
	private void set_IsDonationLimit(bool value) { }

	private void UpdateDonationLimit() { }

	public virtual void UpdateMessage(IApiChannelMessage newMessage) { }

}

