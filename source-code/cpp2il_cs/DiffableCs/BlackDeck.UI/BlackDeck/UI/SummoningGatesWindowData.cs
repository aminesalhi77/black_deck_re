namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummoningGatesWindowData : WindowData
{
	[CompilerGenerated]
	private readonly IReadOnlyList<ISummonItem> <SummonedItems>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<ISummonItem> <SummonedItemsVisible>k__BackingField; //Field offset: 0x18

	public IReadOnlyList<ISummonItem> SummonedItems
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<ISummonItem> SummonedItemsVisible
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SummoningGatesWindowData(IReadOnlyList<ISummonItem> summonedItems, IReadOnlyList<ISummonItem> summonedItemsVisible) { }

	public SummoningGatesWindowData(ISummonItem summonedItem) { }

	[CompilerGenerated]
	public IReadOnlyList<ISummonItem> get_SummonedItems() { }

	[CompilerGenerated]
	public IReadOnlyList<ISummonItem> get_SummonedItemsVisible() { }

}

