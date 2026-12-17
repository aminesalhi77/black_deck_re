namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class StringEqualityRule : PlayFabBaseModel
{
	public QueueRuleAttribute Attribute; //Field offset: 0x10
	public AttributeNotSpecifiedBehavior AttributeNotSpecifiedBehavior; //Field offset: 0x18
	public string DefaultAttributeValue; //Field offset: 0x20
	public StringEqualityRuleExpansion Expansion; //Field offset: 0x28
	public string Name; //Field offset: 0x30
	public Nullable<UInt32> SecondsUntilOptional; //Field offset: 0x38
	public double Weight; //Field offset: 0x40

	public StringEqualityRule() { }

}

