namespace BlackDeck.Data;

internal class ExpCard : ResourceItem, IExpCard, ICardBase, IResourceItem
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <SpriteName>k__BackingField; //Field offset: 0x38

	[Nullable(1)]
	public override string SpriteName
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public ExpCard(ResourceType resourceType, int amount, bool isMergeResource) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_SpriteName() { }

}

