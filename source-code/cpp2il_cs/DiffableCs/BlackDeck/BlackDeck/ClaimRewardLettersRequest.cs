namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class ClaimRewardLettersRequest : BaseRewardClaimRequest<ClaimRewardLettersRequest, ClaimRewardLettersRequestResult>
{
	public IReadOnlyList<UInt64> LettersIds; //Field offset: 0x58

	[JsonConstructor]
	public ClaimRewardLettersRequest() { }

	public ClaimRewardLettersRequest(IReadOnlyList<UInt64> lettersIds) { }

}

