namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class MatchTotalRule : PlayFabBaseModel
{
	public QueueRuleAttribute Attribute; //Field offset: 0x10
	public MatchTotalRuleExpansion Expansion; //Field offset: 0x18
	public double Max; //Field offset: 0x20
	public double Min; //Field offset: 0x28
	public string Name; //Field offset: 0x30
	public Nullable<UInt32> SecondsUntilOptional; //Field offset: 0x38
	public double Weight; //Field offset: 0x40

	public MatchTotalRule() { }

}

