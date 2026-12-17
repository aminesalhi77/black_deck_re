namespace BlackDeck.Data;

internal class AbilityCard : ResourceItem, IAbilityCard, ICardBase, IResourceItem
{
	[CompilerGenerated]
	private readonly int <Rarity>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <SpriteName>k__BackingField; //Field offset: 0x38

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

	public AbilityCard(ResourceType resourceType, int rarity, int amount, bool isMergeResource) { }

	[CompilerGenerated]
	public override int get_Rarity() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_SpriteName() { }

}

