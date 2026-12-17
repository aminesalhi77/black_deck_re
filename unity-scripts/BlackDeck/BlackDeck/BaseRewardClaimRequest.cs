namespace BlackDeck;

public abstract class BaseRewardClaimRequest<TRequest, TResult> : BaseRequest<TRequest, TResult>, IHasSourceData where TRequest : BaseRewardClaimRequest<TRequest, TResult> where TResult : IDataRequestResult, new()
{
	protected SourceData source;

	public SourceData Source
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public BaseRewardClaimRequest()
	{
	}

	public BaseRewardClaimRequest(SourceData source)
	{
	}
}
