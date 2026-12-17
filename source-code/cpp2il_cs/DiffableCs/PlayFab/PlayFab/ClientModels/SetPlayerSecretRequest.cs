namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class SetPlayerSecretRequest : PlayFabRequestCommon
{
	public string EncryptedRequest; //Field offset: 0x18
	public string PlayerSecret; //Field offset: 0x20

	public SetPlayerSecretRequest() { }

}

