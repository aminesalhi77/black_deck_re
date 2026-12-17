namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class FacebookPlayFabIdPair : PlayFabBaseModel
{
	public string FacebookId; //Field offset: 0x10
	public string PlayFabId; //Field offset: 0x18

	public FacebookPlayFabIdPair() { }

}

