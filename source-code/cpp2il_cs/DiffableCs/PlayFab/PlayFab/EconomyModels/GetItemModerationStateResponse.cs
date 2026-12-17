namespace PlayFab.EconomyModels;

public class GetItemModerationStateResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public ModerationState State; //Field offset: 0x20

	public GetItemModerationStateResponse() { }

}

