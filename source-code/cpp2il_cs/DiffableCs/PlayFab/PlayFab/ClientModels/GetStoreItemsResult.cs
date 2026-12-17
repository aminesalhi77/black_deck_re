namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetStoreItemsResult : PlayFabResultCommon
{
	public string CatalogVersion; //Field offset: 0x20
	public StoreMarketingModel MarketingData; //Field offset: 0x28
	public Nullable<SourceType> Source; //Field offset: 0x30
	public List<StoreItem> Store; //Field offset: 0x38
	public string StoreId; //Field offset: 0x40

	public GetStoreItemsResult() { }

}

