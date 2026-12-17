namespace PlayFab.MultiplayerModels;

public class LinearRegionSelectionRuleExpansion : PlayFabBaseModel
{
	public uint Delta; //Field offset: 0x10
	public uint Limit; //Field offset: 0x14
	public uint SecondsBetweenExpansions; //Field offset: 0x18

	public LinearRegionSelectionRuleExpansion() { }

}

