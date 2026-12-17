namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GooglePlayFabIdPair : PlayFabBaseModel
{
	public string GoogleId; //Field offset: 0x10
	public string PlayFabId; //Field offset: 0x18

	public GooglePlayFabIdPair() { }

}

