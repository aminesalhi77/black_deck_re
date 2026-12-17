namespace PlayFab.EconomyModels;

public class UpdateDraftItemResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public CatalogItem Item; //Field offset: 0x20

	public UpdateDraftItemResponse() { }

}

