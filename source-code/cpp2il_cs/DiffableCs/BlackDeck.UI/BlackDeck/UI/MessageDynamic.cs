namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(2)]
public class MessageDynamic : ICustomCellSize, IEquatable<MessageDynamic>
{
	[CompilerGenerated]
	private readonly IBaseChatMessage <ChatMessage>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <CellSize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Nullable<Boolean> <IsLoading>k__BackingField; //Field offset: 0x1C

	public override float CellSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IBaseChatMessage ChatMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Nullable<Boolean> IsLoading
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public MessageDynamic(IBaseChatMessage chatMessage, Nullable<Boolean> isLoading = null) { }

	[NullableContext(1)]
	public override bool Equals(MessageDynamic other) { }

	[CompilerGenerated]
	public override float get_CellSize() { }

	[CompilerGenerated]
	public IBaseChatMessage get_ChatMessage() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_IsLoading() { }

}

