namespace BlackDeck;

public class DataBaseAdRewardClaimRequest<TRequest, TResult> : BaseRewardClaimRequest<TRequest, TResult> where TRequest : notnull, DataBaseAdRewardClaimRequest<TRequest, TResult> where TResult : notnull, IDataRequestResult, new()
{
	public string Place { get; private set; }

	public DataBaseAdRewardClaimRequest()
	{
	}

	public DataBaseAdRewardClaimRequest(SourceData source, string place)
	{
	}
}
