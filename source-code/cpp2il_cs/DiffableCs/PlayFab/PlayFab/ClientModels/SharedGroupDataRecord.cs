namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class SharedGroupDataRecord : PlayFabBaseModel
{
	public DateTime LastUpdated; //Field offset: 0x10
	public string LastUpdatedBy; //Field offset: 0x18
	public Nullable<UserDataPermission> Permission; //Field offset: 0x20
	public string Value; //Field offset: 0x28

	public SharedGroupDataRecord() { }

}

