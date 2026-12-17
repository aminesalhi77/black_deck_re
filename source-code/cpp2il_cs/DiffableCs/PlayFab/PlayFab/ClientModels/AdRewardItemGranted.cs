namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class AdRewardItemGranted : PlayFabBaseModel
{
	public string CatalogId; //Field offset: 0x10
	public string DisplayName; //Field offset: 0x18
	public string InstanceId; //Field offset: 0x20
	public string ItemId; //Field offset: 0x28

	public AdRewardItemGranted() { }

}

