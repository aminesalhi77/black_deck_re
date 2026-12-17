namespace PlayFab.ClientModels;

public class AddGenericIDRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public GenericServiceId GenericId; //Field offset: 0x18

	public AddGenericIDRequest() { }

}

