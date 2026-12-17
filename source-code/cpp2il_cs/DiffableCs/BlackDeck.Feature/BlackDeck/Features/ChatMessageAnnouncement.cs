namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class ChatMessageAnnouncement : BaseChatMessage, IChatMessageAnnouncement, IBaseChatMessage
{
	[CompilerGenerated]
	private readonly NetworkChatMessageContentGuildAnnouncement <ContentGuildAnnouncement>k__BackingField; //Field offset: 0x28

	public override NetworkChatMessageContentGuildAnnouncement ContentGuildAnnouncement
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ChatMessageAnnouncement(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContentGuildAnnouncement contentGuildAnnouncement) { }

	[CompilerGenerated]
	public override NetworkChatMessageContentGuildAnnouncement get_ContentGuildAnnouncement() { }

}

