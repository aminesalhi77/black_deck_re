namespace BlackDeck.Data;

public sealed class DataEventCardCollectionLimitReached : IDataEventCardCollectionLimitReached, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private bool <IsUnitCardsLimitReached>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsHeroCardsLimitReached>k__BackingField; //Field offset: 0x11

	public override bool IsHeroCardsLimitReached
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override bool IsUnitCardsLimitReached
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public DataEventCardCollectionLimitReached() { }

	[CompilerGenerated]
	public override bool get_IsHeroCardsLimitReached() { }

	[CompilerGenerated]
	public override bool get_IsUnitCardsLimitReached() { }

	[CompilerGenerated]
	public void set_IsHeroCardsLimitReached(bool value) { }

	[CompilerGenerated]
	public void set_IsUnitCardsLimitReached(bool value) { }

}

