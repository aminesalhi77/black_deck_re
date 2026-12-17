namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class RolloverContainerRegistryCredentialsResponse : PlayFabResultCommon
{
	public string DnsName; //Field offset: 0x20
	public string Password; //Field offset: 0x28
	public string Username; //Field offset: 0x30

	public RolloverContainerRegistryCredentialsResponse() { }

}

