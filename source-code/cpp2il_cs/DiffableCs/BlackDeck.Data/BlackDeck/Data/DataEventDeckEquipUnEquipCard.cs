namespace BlackDeck.Data;

public sealed class DataEventDeckEquipUnEquipCard : IDataEventDeckEquipUnEquipCard, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly IReadOnlyList<IDataModelCard> <Cards>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public IReadOnlyList<IDataModelCard> Cards
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public DataEventDeckEquipUnEquipCard() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public IReadOnlyList<IDataModelCard> get_Cards() { }

}

