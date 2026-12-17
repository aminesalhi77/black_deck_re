namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class PSNAccountPlayFabIdPair : PlayFabBaseModel
{
	public string PlayFabId; //Field offset: 0x10
	public string PSNAccountId; //Field offset: 0x18

	public PSNAccountPlayFabIdPair() { }

}

