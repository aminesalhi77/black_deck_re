namespace PlayFab.MultiplayerModels;

public class CustomSetIntersectionRuleExpansion : PlayFabBaseModel
{
	[Nullable(1)]
	public List<OverrideUnsignedInt> MinIntersectionSizeOverrides; //Field offset: 0x10
	public uint SecondsBetweenExpansions; //Field offset: 0x18

	public CustomSetIntersectionRuleExpansion() { }

}

