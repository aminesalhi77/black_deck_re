namespace BlackDeck;

public sealed class DataEventShopPackPurchase : IDataEventShopPackPurchase, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <PackId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsAdReward>k__BackingField; //Field offset: 0x18

	public override bool IsAdReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override string PackId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventShopPackPurchase(string packId, bool isAdReward) { }

	[CompilerGenerated]
	public override bool get_IsAdReward() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_PackId() { }

}

