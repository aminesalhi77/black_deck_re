namespace PlayFab.MultiplayerModels;

public class LinearTeamSizeBalanceRuleExpansion : PlayFabBaseModel
{
	public uint Delta; //Field offset: 0x10
	public Nullable<UInt32> Limit; //Field offset: 0x14
	public uint SecondsBetweenExpansions; //Field offset: 0x1C

	public LinearTeamSizeBalanceRuleExpansion() { }

}

