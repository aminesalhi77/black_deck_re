namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class MatchTotalRuleExpansion : PlayFabBaseModel
{
	public List<OverrideDouble> MaxOverrides; //Field offset: 0x10
	public List<OverrideDouble> MinOverrides; //Field offset: 0x18
	public uint SecondsBetweenExpansions; //Field offset: 0x20

	public MatchTotalRuleExpansion() { }

}

