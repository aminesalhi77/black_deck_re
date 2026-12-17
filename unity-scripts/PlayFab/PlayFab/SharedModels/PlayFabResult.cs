namespace PlayFab.SharedModels;

public class PlayFabResult<TResult> where TResult : notnull, PlayFabResultCommon
{
	public TResult Result;

	public object CustomData;
}
