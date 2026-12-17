namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UserFacebookInfo : PlayFabBaseModel
{
	public string FacebookId; //Field offset: 0x10
	public string FullName; //Field offset: 0x18

	public UserFacebookInfo() { }

}

