namespace PlayFab.ExperimentationModels;

[Nullable(0)]
[NullableContext(1)]
public class Experiment : PlayFabBaseModel
{
	public string Description; //Field offset: 0x10
	public Nullable<DateTime> EndDate; //Field offset: 0x18
	public string ExclusionGroupId; //Field offset: 0x28
	public Nullable<UInt32> ExclusionGroupTrafficAllocation; //Field offset: 0x30
	public Nullable<ExperimentType> ExperimentType; //Field offset: 0x38
	public string Id; //Field offset: 0x40
	public string Name; //Field offset: 0x48
	public string SegmentId; //Field offset: 0x50
	public DateTime StartDate; //Field offset: 0x58
	public Nullable<ExperimentState> State; //Field offset: 0x60
	public List<String> TitlePlayerAccountTestIds; //Field offset: 0x68
	public List<Variant> Variants; //Field offset: 0x70

	public Experiment() { }

}

