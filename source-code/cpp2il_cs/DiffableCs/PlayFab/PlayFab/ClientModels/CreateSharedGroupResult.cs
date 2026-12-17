namespace PlayFab.ClientModels;

public class CreateSharedGroupResult : PlayFabResultCommon
{
	[Nullable(1)]
	public string SharedGroupId; //Field offset: 0x20

	public CreateSharedGroupResult() { }

}

