namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataEventMakeFoilCard : IDataEventMakeFoilCard, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly IDataModelCard <CardModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsMigration>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Source>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <FoilCardsCount>k__BackingField; //Field offset: 0x28

	public override IDataModelCard CardModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int FoilCardsCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsMigration
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventMakeFoilCard(IDataModelCard cardModel, string source, int foilCardsCount) { }

	public DataEventMakeFoilCard(IDataModelCard cardModel, bool isMigration, int foilCardsCount) { }

	[CompilerGenerated]
	public override IDataModelCard get_CardModel() { }

	[CompilerGenerated]
	public override int get_FoilCardsCount() { }

	[CompilerGenerated]
	public override bool get_IsMigration() { }

	[CompilerGenerated]
	public override string get_Source() { }

}

