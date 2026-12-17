namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UnlockContainerItemResult : PlayFabResultCommon
{
	public List<ItemInstance> GrantedItems; //Field offset: 0x20
	public string UnlockedItemInstanceId; //Field offset: 0x28
	public string UnlockedWithItemInstanceId; //Field offset: 0x30
	public Dictionary<String, UInt32> VirtualCurrency; //Field offset: 0x38

	public UnlockContainerItemResult() { }

}

