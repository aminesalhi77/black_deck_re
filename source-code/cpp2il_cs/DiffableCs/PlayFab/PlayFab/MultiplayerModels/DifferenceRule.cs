namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class DifferenceRule : PlayFabBaseModel
{
	public QueueRuleAttribute Attribute; //Field offset: 0x10
	public AttributeNotSpecifiedBehavior AttributeNotSpecifiedBehavior; //Field offset: 0x18
	public CustomDifferenceRuleExpansion CustomExpansion; //Field offset: 0x20
	public Nullable<Double> DefaultAttributeValue; //Field offset: 0x28
	public double Difference; //Field offset: 0x38
	public LinearDifferenceRuleExpansion LinearExpansion; //Field offset: 0x40
	public AttributeMergeFunction MergeFunction; //Field offset: 0x48
	public string Name; //Field offset: 0x50
	public Nullable<UInt32> SecondsUntilOptional; //Field offset: 0x58
	public double Weight; //Field offset: 0x60

	public DifferenceRule() { }

}

