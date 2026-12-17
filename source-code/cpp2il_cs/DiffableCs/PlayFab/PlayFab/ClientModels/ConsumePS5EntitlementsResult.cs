namespace PlayFab.ClientModels;

public class ConsumePS5EntitlementsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<ItemInstance> Items; //Field offset: 0x20

	public ConsumePS5EntitlementsResult() { }

}

