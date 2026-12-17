namespace PlayFab.ClientModels;

public class ConsumeItemResult : PlayFabResultCommon
{
	[Nullable(1)]
	public string ItemInstanceId; //Field offset: 0x20
	public int RemainingUses; //Field offset: 0x28

	public ConsumeItemResult() { }

}

