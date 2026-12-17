namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class RegionSelectionRule : PlayFabBaseModel
{
	public CustomRegionSelectionRuleExpansion CustomExpansion; //Field offset: 0x10
	public LinearRegionSelectionRuleExpansion LinearExpansion; //Field offset: 0x18
	public uint MaxLatency; //Field offset: 0x20
	public string Name; //Field offset: 0x28
	public string Path; //Field offset: 0x30
	public Nullable<UInt32> SecondsUntilOptional; //Field offset: 0x38
	public double Weight; //Field offset: 0x40

	public RegionSelectionRule() { }

}

