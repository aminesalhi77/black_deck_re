namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class ChatMessageTransfer : BaseChatMessage, IChatMessageTransfer, IBaseChatMessage
{
	[CompilerGenerated]
	private readonly NetworkChatMessageContentTransfer <ContentTransfer>k__BackingField; //Field offset: 0x28

	public override NetworkChatMessageContentTransfer ContentTransfer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ChatMessageTransfer(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContentTransfer contentTransfer) { }

	[CompilerGenerated]
	public override NetworkChatMessageContentTransfer get_ContentTransfer() { }

}

