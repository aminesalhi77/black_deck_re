namespace PlayFab.ClientModels;

public class ConsumeXboxEntitlementsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<ItemInstance> Items; //Field offset: 0x20

	public ConsumeXboxEntitlementsResult() { }

}

