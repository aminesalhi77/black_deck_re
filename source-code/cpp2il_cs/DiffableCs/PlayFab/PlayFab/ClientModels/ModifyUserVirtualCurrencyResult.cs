namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ModifyUserVirtualCurrencyResult : PlayFabResultCommon
{
	public int Balance; //Field offset: 0x20
	public int BalanceChange; //Field offset: 0x24
	public string PlayFabId; //Field offset: 0x28
	public string VirtualCurrency; //Field offset: 0x30

	public ModifyUserVirtualCurrencyResult() { }

}

