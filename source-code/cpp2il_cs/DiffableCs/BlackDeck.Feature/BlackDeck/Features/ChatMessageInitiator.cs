namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class ChatMessageInitiator : BaseChatMessage, IChatMessageInitiator, IBaseChatMessage
{
	[CompilerGenerated]
	private readonly NetworkChatMessageContentInitiator <ContentInitiator>k__BackingField; //Field offset: 0x28

	public override NetworkChatMessageContentInitiator ContentInitiator
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ChatMessageInitiator(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContentInitiator contentInitiator) { }

	[CompilerGenerated]
	public override NetworkChatMessageContentInitiator get_ContentInitiator() { }

}

