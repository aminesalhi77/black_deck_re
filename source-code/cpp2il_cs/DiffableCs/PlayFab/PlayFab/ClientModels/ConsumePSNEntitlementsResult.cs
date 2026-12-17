namespace PlayFab.ClientModels;

public class ConsumePSNEntitlementsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<ItemInstance> ItemsGranted; //Field offset: 0x20

	public ConsumePSNEntitlementsResult() { }

}

