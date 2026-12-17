namespace PlayFab.EconomyModels;

public class CreateDraftItemResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public CatalogItem Item; //Field offset: 0x20

	public CreateDraftItemResponse() { }

}

