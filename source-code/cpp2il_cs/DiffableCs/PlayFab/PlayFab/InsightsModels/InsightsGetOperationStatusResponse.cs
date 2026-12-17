namespace PlayFab.InsightsModels;

[Nullable(0)]
[NullableContext(1)]
public class InsightsGetOperationStatusResponse : PlayFabResultCommon
{
	public string Message; //Field offset: 0x20
	public DateTime OperationCompletedTime; //Field offset: 0x28
	public string OperationId; //Field offset: 0x30
	public DateTime OperationLastUpdated; //Field offset: 0x38
	public DateTime OperationStartedTime; //Field offset: 0x40
	public string OperationType; //Field offset: 0x48
	public int OperationValue; //Field offset: 0x50
	public string Status; //Field offset: 0x58

	public InsightsGetOperationStatusResponse() { }

}

