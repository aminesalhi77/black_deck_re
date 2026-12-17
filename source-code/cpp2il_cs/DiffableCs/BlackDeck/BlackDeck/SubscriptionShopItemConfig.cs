namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class SubscriptionShopItemConfig : IShopItemConfig
{
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <ProductId>k__BackingField; //Field offset: 0x18

	public override string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string ProductId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SubscriptionShopItemConfig(string id, string productId) { }

	[CompilerGenerated]
	public override string get_Id() { }

	[CompilerGenerated]
	public override string get_ProductId() { }

}

