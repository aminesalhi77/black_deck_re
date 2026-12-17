namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class DataEventOfferPurchased : IDataEventOfferPurchased, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <OfferId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelItem> <Rewards>k__BackingField; //Field offset: 0x18

	public override string OfferId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataModelItem> Rewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventOfferPurchased(string offerId, IReadOnlyList<IDataModelItem> rewards) { }

	[CompilerGenerated]
	public override string get_OfferId() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelItem> get_Rewards() { }

}

