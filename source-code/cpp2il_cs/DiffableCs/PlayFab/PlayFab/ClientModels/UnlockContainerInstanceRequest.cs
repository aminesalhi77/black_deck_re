namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UnlockContainerInstanceRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string CharacterId; //Field offset: 0x20
	public string ContainerItemInstanceId; //Field offset: 0x28
	public Dictionary<String, String> CustomTags; //Field offset: 0x30
	public string KeyItemInstanceId; //Field offset: 0x38

	public UnlockContainerInstanceRequest() { }

}

