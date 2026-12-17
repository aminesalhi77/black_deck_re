namespace PlayFab.ExperimentationModels;

[Nullable(0)]
[NullableContext(1)]
public class Scorecard : PlayFabBaseModel
{
	public string DateGenerated; //Field offset: 0x10
	public string Duration; //Field offset: 0x18
	public double EventsProcessed; //Field offset: 0x20
	public string ExperimentId; //Field offset: 0x28
	public string ExperimentName; //Field offset: 0x30
	public Nullable<AnalysisTaskState> LatestJobStatus; //Field offset: 0x38
	public bool SampleRatioMismatch; //Field offset: 0x40
	public List<ScorecardDataRow> ScorecardDataRows; //Field offset: 0x48

	public Scorecard() { }

}

