namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class SummonLiveOpsClaimRewardRequest : BaseRequest<SummonLiveOpsClaimRewardRequest, SummonLiveOpsClaimRewardRequestResult>
{
	public string LiveOpsId; //Field offset: 0x48

	[JsonConstructor]
	public SummonLiveOpsClaimRewardRequest() { }

	public SummonLiveOpsClaimRewardRequest(string liveOpsId) { }

}

