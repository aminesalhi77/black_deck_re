namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataEventDeckCardChanged : IDataEventDeckCardChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly IDataModelCard <DeckCard>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsUpdateAutoEquipDeck>k__BackingField; //Field offset: 0x18

	public override IDataModelCard DeckCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsUpdateAutoEquipDeck
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventDeckCardChanged() { }

	public DataEventDeckCardChanged(IDataModelCard deckCard) { }

	public DataEventDeckCardChanged(IDataModelCard deckCard, bool isUpdateAutoEquipDeck) { }

	[CompilerGenerated]
	public override IDataModelCard get_DeckCard() { }

	[CompilerGenerated]
	public override bool get_IsUpdateAutoEquipDeck() { }

}

