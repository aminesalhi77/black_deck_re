namespace PlayFab.ClientModels;

public class UserDataRecord : PlayFabBaseModel
{
	public DateTime LastUpdated; //Field offset: 0x10
	public Nullable<UserDataPermission> Permission; //Field offset: 0x18
	[Nullable(1)]
	public string Value; //Field offset: 0x20

	public UserDataRecord() { }

}

