namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class AttributeInstallRequest : PlayFabRequestCommon
{
	public string Adid; //Field offset: 0x18
	public string Idfa; //Field offset: 0x20

	public AttributeInstallRequest() { }

}

