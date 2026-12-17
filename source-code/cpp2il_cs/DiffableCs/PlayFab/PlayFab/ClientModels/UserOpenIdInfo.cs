namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UserOpenIdInfo : PlayFabBaseModel
{
	public string ConnectionId; //Field offset: 0x10
	public string Issuer; //Field offset: 0x18
	public string Subject; //Field offset: 0x20

	public UserOpenIdInfo() { }

}

