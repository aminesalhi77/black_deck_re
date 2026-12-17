namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseMessagePanel : PoolElement
{
	[CompilerGenerated]
	private IBaseChatMessage <ChatMessage>k__BackingField; //Field offset: 0x50

	public private IBaseChatMessage ChatMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected BaseMessagePanel() { }

	[CompilerGenerated]
	public IBaseChatMessage get_ChatMessage() { }

	public abstract float GetHeight(IBaseChatMessage chatMessage) { }

	[CompilerGenerated]
	private void set_ChatMessage(IBaseChatMessage value) { }

	public override void Setup(IBaseChatMessage chatMessage) { }

}

