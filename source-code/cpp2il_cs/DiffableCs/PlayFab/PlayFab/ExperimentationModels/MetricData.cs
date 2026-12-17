namespace PlayFab.ExperimentationModels;

[Nullable(0)]
[NullableContext(1)]
public class MetricData : PlayFabBaseModel
{
	public double ConfidenceIntervalEnd; //Field offset: 0x10
	public double ConfidenceIntervalStart; //Field offset: 0x18
	public float DeltaAbsoluteChange; //Field offset: 0x20
	public float DeltaRelativeChange; //Field offset: 0x24
	public string InternalName; //Field offset: 0x28
	public string Movement; //Field offset: 0x30
	public string Name; //Field offset: 0x38
	public float PMove; //Field offset: 0x40
	public float PValue; //Field offset: 0x44
	public float PValueThreshold; //Field offset: 0x48
	public string StatSigLevel; //Field offset: 0x50
	public float StdDev; //Field offset: 0x58
	public float Value; //Field offset: 0x5C

	public MetricData() { }

}

