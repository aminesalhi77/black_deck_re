namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class UpdateCatalogConfigRequest : PlayFabRequestCommon
{
	public CatalogConfig Config; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20

	public UpdateCatalogConfigRequest() { }

}

