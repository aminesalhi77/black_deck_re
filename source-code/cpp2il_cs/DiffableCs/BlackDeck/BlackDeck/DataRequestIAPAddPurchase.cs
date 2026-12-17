namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestIAPAddPurchase : BaseRequest<DataRequestIAPAddPurchase, DataResultIAPAddPurchase>
{
	public long Time; //Field offset: 0x48
	public string ProductId; //Field offset: 0x50
	[Nullable(2)]
	public string OfferId; //Field offset: 0x58
	public IReadOnlyList<IDataModelItem> Loot; //Field offset: 0x60
	[Nullable(2)]
	public string PlacementId; //Field offset: 0x68

	public DataRequestIAPAddPurchase(long time, string productId, string offerId, IReadOnlyList<IDataModelItem> loot, string placementId) { }

}

