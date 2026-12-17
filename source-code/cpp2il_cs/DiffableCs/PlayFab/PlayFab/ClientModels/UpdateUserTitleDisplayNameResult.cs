namespace PlayFab.ClientModels;

public class UpdateUserTitleDisplayNameResult : PlayFabResultCommon
{
	[Nullable(1)]
	public string DisplayName; //Field offset: 0x20

	public UpdateUserTitleDisplayNameResult() { }

}

