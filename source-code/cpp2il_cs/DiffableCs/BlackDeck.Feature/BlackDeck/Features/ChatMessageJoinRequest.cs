namespace BlackDeck.Features;

public class ChatMessageJoinRequest : ChatMessage, IChatMessageJoinRequest, IChatMessage, IBaseChatMessage
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly NetworkChatMessageContentJoinRequest <ContentJoinRequest>k__BackingField; //Field offset: 0x30

	[Nullable(1)]
	public override NetworkChatMessageContentJoinRequest ContentJoinRequest
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public ChatMessageJoinRequest(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkUserInfo userInfo, NetworkChatMessageContentJoinRequest contentJoinRequest) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override NetworkChatMessageContentJoinRequest get_ContentJoinRequest() { }

}

