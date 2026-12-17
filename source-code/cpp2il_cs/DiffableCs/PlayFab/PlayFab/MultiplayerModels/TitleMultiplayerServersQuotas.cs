namespace PlayFab.MultiplayerModels;

public class TitleMultiplayerServersQuotas : PlayFabBaseModel
{
	[Nullable(1)]
	public List<CoreCapacity> CoreCapacities; //Field offset: 0x10

	public TitleMultiplayerServersQuotas() { }

}

