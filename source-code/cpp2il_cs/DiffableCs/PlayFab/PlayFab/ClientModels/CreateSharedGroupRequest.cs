namespace PlayFab.ClientModels;

public class CreateSharedGroupRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public string SharedGroupId; //Field offset: 0x18

	public CreateSharedGroupRequest() { }

}

