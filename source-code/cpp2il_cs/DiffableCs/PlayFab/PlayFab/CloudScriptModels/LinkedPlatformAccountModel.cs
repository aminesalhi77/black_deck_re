namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class LinkedPlatformAccountModel : PlayFabBaseModel
{
	public string Email; //Field offset: 0x10
	public Nullable<LoginIdentityProvider> Platform; //Field offset: 0x18
	public string PlatformUserId; //Field offset: 0x20
	public string Username; //Field offset: 0x28

	public LinkedPlatformAccountModel() { }

}

