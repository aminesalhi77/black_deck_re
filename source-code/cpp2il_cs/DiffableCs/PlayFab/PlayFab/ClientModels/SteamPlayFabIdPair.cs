namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class SteamPlayFabIdPair : PlayFabBaseModel
{
	public string PlayFabId; //Field offset: 0x10
	public string SteamStringId; //Field offset: 0x18

	public SteamPlayFabIdPair() { }

}

