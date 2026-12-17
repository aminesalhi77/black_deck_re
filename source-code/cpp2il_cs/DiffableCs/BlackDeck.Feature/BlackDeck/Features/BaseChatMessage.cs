namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseChatMessage : IBaseChatMessage
{
	private IApiChannelMessage _message; //Field offset: 0x10
	private long _createTimeTicks; //Field offset: 0x18
	[CompilerGenerated]
	private readonly NetworkChatMessage <MessageInfo>k__BackingField; //Field offset: 0x20

	public override long CreateTimeTicks
	{
		 get { } //Length: 8
	}

	public override IApiChannelMessage Message
	{
		 get { } //Length: 8
	}

	public override NetworkChatMessage MessageInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected BaseChatMessage(IApiChannelMessage message, NetworkChatMessage messageInfo) { }

	public override long get_CreateTimeTicks() { }

	public override IApiChannelMessage get_Message() { }

	[CompilerGenerated]
	public override NetworkChatMessage get_MessageInfo() { }

	public override bool IsNeedRemoveMessageAfterUpdate() { }

	private void SetMessage(IApiChannelMessage message) { }

	public override void UpdateMessage(IApiChannelMessage newMessage) { }

}

