namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
internal class PurchaseDungeonOpenRequestHandler : DataPurchaseRequestHandler
{

	public PurchaseDungeonOpenRequestHandler() { }

	protected virtual List<IDataEventBase> ApplyBoughtItems(PurchaseRequestBase inRequest, IDataRequestContext context, IGameTime time1) { }

	protected virtual IReadOnlyDictionary<ResourceType, Int32> GetPrice(PurchaseRequestBase inRequest, IDataRequestContext context) { }

}

