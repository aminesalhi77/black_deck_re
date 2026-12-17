namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class TwitchPlayFabIdPair : PlayFabBaseModel
{
	public string PlayFabId; //Field offset: 0x10
	public string TwitchId; //Field offset: 0x18

	public TwitchPlayFabIdPair() { }

}

