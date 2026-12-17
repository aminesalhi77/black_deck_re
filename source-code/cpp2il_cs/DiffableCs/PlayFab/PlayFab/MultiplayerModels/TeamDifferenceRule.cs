namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class TeamDifferenceRule : PlayFabBaseModel
{
	public QueueRuleAttribute Attribute; //Field offset: 0x10
	public CustomTeamDifferenceRuleExpansion CustomExpansion; //Field offset: 0x18
	public double DefaultAttributeValue; //Field offset: 0x20
	public double Difference; //Field offset: 0x28
	public LinearTeamDifferenceRuleExpansion LinearExpansion; //Field offset: 0x30
	public string Name; //Field offset: 0x38
	public Nullable<UInt32> SecondsUntilOptional; //Field offset: 0x40

	public TeamDifferenceRule() { }

}

