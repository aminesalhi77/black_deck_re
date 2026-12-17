namespace BlackDeck.Data;

public sealed class DataEventCardFoilReset : IDataEventCardFoilReset, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly int <ResetLevelsCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <ReturnEssenceAmount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <LeftFoilCardsCount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <CardId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SourceData <Source>k__BackingField; //Field offset: 0x28

	[Nullable(1)]
	public override string CardId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public override int LeftFoilCardsCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int ResetLevelsCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int ReturnEssenceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override SourceData Source
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	[NullableContext(1)]
	public DataEventCardFoilReset(int resetLevelsCount, int returnEssenceAmount, int leftFoilCardsCount, string cardId, SourceData source) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override int get_LeftFoilCardsCount() { }

	[CompilerGenerated]
	public override int get_ResetLevelsCount() { }

	[CompilerGenerated]
	public override int get_ReturnEssenceAmount() { }

	[CompilerGenerated]
	public override SourceData get_Source() { }

}

