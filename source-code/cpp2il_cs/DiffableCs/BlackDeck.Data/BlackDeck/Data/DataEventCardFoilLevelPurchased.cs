namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventCardFoilLevelPurchased : IDataEventCardFoilLevelPurchased, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Source>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <LevelsCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <TotalPrice>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly bool <IsMaxUpgrade>k__BackingField; //Field offset: 0x28

	public override string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsMaxUpgrade
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int LevelsCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int TotalPrice
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventCardFoilLevelPurchased(string cardId, string source, int levelsCount, int totalPrice, bool isMaxUpgrade) { }

	[CompilerGenerated]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override bool get_IsMaxUpgrade() { }

	[CompilerGenerated]
	public override int get_LevelsCount() { }

	[CompilerGenerated]
	public override string get_Source() { }

	[CompilerGenerated]
	public override int get_TotalPrice() { }

}

