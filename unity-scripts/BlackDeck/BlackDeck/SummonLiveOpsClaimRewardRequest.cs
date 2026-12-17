using Newtonsoft.Json;

namespace BlackDeck;

public sealed class SummonLiveOpsClaimRewardRequest : BaseRequest<SummonLiveOpsClaimRewardRequest, SummonLiveOpsClaimRewardRequestResult>
{
	public string LiveOpsId;

	[JsonConstructor]
	public SummonLiveOpsClaimRewardRequest()
	{
	}

	public SummonLiveOpsClaimRewardRequest(string liveOpsId)
	{
	}
}
