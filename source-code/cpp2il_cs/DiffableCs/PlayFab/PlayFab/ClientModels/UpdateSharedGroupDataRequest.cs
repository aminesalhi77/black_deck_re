namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UpdateSharedGroupDataRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Dictionary<String, String> Data; //Field offset: 0x20
	public List<String> KeysToRemove; //Field offset: 0x28
	public Nullable<UserDataPermission> Permission; //Field offset: 0x30
	public string SharedGroupId; //Field offset: 0x38

	public UpdateSharedGroupDataRequest() { }

}

