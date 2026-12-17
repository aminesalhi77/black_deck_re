namespace PlayFab.ExperimentationModels;

[Nullable(0)]
[NullableContext(1)]
public class ScorecardDataRow : PlayFabBaseModel
{
	public bool IsControl; //Field offset: 0x10
	public Dictionary<String, MetricData> MetricDataRows; //Field offset: 0x18
	public uint PlayerCount; //Field offset: 0x20
	public string VariantName; //Field offset: 0x28

	public ScorecardDataRow() { }

}

