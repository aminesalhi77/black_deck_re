namespace PlayFab.EconomyModels;

public class GetCatalogConfigResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public CatalogConfig Config; //Field offset: 0x20

	public GetCatalogConfigResponse() { }

}

