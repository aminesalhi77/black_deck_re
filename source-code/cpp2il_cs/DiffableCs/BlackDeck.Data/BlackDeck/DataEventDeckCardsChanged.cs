namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventDeckCardsChanged : IDataEventDeckCardsChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <Cards>k__BackingField; //Field offset: 0x10

	public override IReadOnlyList<IDataModelCard> Cards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DataEventDeckCardsChanged(IReadOnlyList<IDataModelCard> cards) { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_Cards() { }

	[CompilerGenerated]
	public override void set_Cards(IReadOnlyList<IDataModelCard> value) { }

}

