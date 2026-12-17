namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class ChatMessageGuildEdit : BaseChatMessage, IChatMessageGuildEdit, IBaseChatMessage
{
	[CompilerGenerated]
	private readonly NetworkChatMessageContentGuildEdit <ContentGuildEdit>k__BackingField; //Field offset: 0x28

	public override NetworkChatMessageContentGuildEdit ContentGuildEdit
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ChatMessageGuildEdit(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContentGuildEdit contentGuildEdit) { }

	[CompilerGenerated]
	public override NetworkChatMessageContentGuildEdit get_ContentGuildEdit() { }

}

