namespace PlayFab.InsightsModels;

[Nullable(0)]
[NullableContext(1)]
public class InsightsOperationResponse : PlayFabResultCommon
{
	public string Message; //Field offset: 0x20
	public string OperationId; //Field offset: 0x28
	public string OperationType; //Field offset: 0x30

	public InsightsOperationResponse() { }

}

