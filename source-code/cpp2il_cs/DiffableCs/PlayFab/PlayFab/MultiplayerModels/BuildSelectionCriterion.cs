namespace PlayFab.MultiplayerModels;

public class BuildSelectionCriterion : PlayFabBaseModel
{
	[Nullable(1)]
	public Dictionary<String, UInt32> BuildWeightDistribution; //Field offset: 0x10

	public BuildSelectionCriterion() { }

}

