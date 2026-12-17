namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class StoreMarketingModel : PlayFabBaseModel
{
	public string Description; //Field offset: 0x10
	public string DisplayName; //Field offset: 0x18
	public object Metadata; //Field offset: 0x20

	public StoreMarketingModel() { }

}

