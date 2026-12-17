namespace PlayFab.MultiplayerModels;

public class LinearTeamDifferenceRuleExpansion : PlayFabBaseModel
{
	public double Delta; //Field offset: 0x10
	public Nullable<Double> Limit; //Field offset: 0x18
	public uint SecondsBetweenExpansions; //Field offset: 0x28

	public LinearTeamDifferenceRuleExpansion() { }

}

