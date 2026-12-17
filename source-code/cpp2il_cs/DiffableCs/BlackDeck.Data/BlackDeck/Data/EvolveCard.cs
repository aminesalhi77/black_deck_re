namespace BlackDeck.Data;

internal class EvolveCard : ResourceItem, IEvolveCard, ICardBase, IResourceItem
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <SpriteName>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <Rarity>k__BackingField; //Field offset: 0x40

	public override int Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override string SpriteName
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public EvolveCard(ResourceType resourceType, int rarity, int amount, bool isMergeResource) { }

	[CompilerGenerated]
	public override int get_Rarity() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_SpriteName() { }

}

