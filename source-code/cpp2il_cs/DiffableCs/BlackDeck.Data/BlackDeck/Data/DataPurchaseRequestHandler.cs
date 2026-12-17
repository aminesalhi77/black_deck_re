namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal abstract class DataPurchaseRequestHandler : DataHandlerBase<PurchaseRequestBase, PurchaseRequestResult>
{

	protected DataPurchaseRequestHandler() { }

	protected override List<IDataEventBase> ApplyBoughtItems(PurchaseRequestBase inRequest, IDataRequestContext context, IGameTime time) { }

	protected override List<IDataEventBase> ApplyBoughtItemsWithLimits(PurchaseRequestBase inRequest, IDataRequestContext context, IGameRandom random) { }

	protected override IReadOnlyList<IDataModelItem> GetItems(PurchaseRequestBase inRequest, IDataRequestContext context) { }

	protected override IReadOnlyDictionary<ResourceType, Int32> GetPrice(PurchaseRequestBase inRequest, IDataRequestContext context) { }

	protected virtual bool HandleRequest(PurchaseRequestBase request, IDataRequestContext context) { }

}

