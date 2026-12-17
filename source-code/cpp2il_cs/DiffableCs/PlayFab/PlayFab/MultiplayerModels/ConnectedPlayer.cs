namespace PlayFab.MultiplayerModels;

public class ConnectedPlayer : PlayFabBaseModel
{
	[Nullable(1)]
	public string PlayerId; //Field offset: 0x10

	public ConnectedPlayer() { }

}

