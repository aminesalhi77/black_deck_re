namespace PlayFab.ClientModels;

public class ConsumeMicrosoftStoreEntitlementsResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<ItemInstance> Items; //Field offset: 0x20

	public ConsumeMicrosoftStoreEntitlementsResponse() { }

}

