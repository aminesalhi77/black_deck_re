namespace PlayFab.MultiplayerModels;

public class StringEqualityRuleExpansion : PlayFabBaseModel
{
	[Nullable(1)]
	public List<Boolean> EnabledOverrides; //Field offset: 0x10
	public uint SecondsBetweenExpansions; //Field offset: 0x18

	public StringEqualityRuleExpansion() { }

}

