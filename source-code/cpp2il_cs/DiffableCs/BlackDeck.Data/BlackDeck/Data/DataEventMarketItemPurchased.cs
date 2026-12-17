namespace BlackDeck.Data;

public class DataEventMarketItemPurchased : IDataEventMarketItemPurchased, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly ResourceType <SpendResource>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <SpendAmount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[Nullable(1)]
	private readonly IDataModelItem <BuyItem>k__BackingField; //Field offset: 0x18

	[Nullable(1)]
	public override IDataModelItem BuyItem
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public override int SpendAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override ResourceType SpendResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventMarketItemPurchased(ResourceType spendResource, int spendAmount, IDataModelItem buyItem) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IDataModelItem get_BuyItem() { }

	[CompilerGenerated]
	public override int get_SpendAmount() { }

	[CompilerGenerated]
	public override ResourceType get_SpendResource() { }

}

