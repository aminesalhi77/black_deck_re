namespace BlackDeck.Data;

public sealed class DataEventGuildShopItemPurchased : IDataEventGuildShopItemPurchased, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <SlotId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <BuyCount>k__BackingField; //Field offset: 0x18

	public override int BuyCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override string SlotId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventGuildShopItemPurchased(string slotId, int buyCount) { }

	[CompilerGenerated]
	public override int get_BuyCount() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_SlotId() { }

}

