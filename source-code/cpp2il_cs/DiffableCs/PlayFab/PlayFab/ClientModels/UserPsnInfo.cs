namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UserPsnInfo : PlayFabBaseModel
{
	public string PsnAccountId; //Field offset: 0x10
	public string PsnOnlineId; //Field offset: 0x18

	public UserPsnInfo() { }

}

