namespace BlackDeck.Data;

public sealed class DataEventDeckCreated : IDataEventDeckCreated, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <DeckId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsGodsDeck>k__BackingField; //Field offset: 0x18

	[Nullable(1)]
	public override string DeckId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public override bool IsGodsDeck
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventDeckCreated(bool isGodsDeck, string deckId) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_DeckId() { }

	[CompilerGenerated]
	public override bool get_IsGodsDeck() { }

}

