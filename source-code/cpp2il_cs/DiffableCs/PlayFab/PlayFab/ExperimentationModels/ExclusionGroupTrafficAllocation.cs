namespace PlayFab.ExperimentationModels;

public class ExclusionGroupTrafficAllocation : PlayFabBaseModel
{
	[Nullable(1)]
	public string ExperimentId; //Field offset: 0x10
	public uint TrafficAllocation; //Field offset: 0x18

	public ExclusionGroupTrafficAllocation() { }

}

