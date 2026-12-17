namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class ChatMessageText : ChatMessage, IChatMessageText, IChatMessage, IBaseChatMessage
{
	[CompilerGenerated]
	private string <MessageText>k__BackingField; //Field offset: 0x30

	public private override string MessageText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ChatMessageText(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContent contentMessage) { }

	[CompilerGenerated]
	public override string get_MessageText() { }

	[CompilerGenerated]
	private void set_MessageText(string value) { }

	public virtual void UpdateMessage(IApiChannelMessage newMessage) { }

}

