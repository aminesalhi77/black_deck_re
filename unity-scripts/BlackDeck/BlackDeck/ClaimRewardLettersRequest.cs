using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public class ClaimRewardLettersRequest : BaseRewardClaimRequest<ClaimRewardLettersRequest, ClaimRewardLettersRequestResult>
{
	public IReadOnlyList<ulong> LettersIds;

	[JsonConstructor]
	public ClaimRewardLettersRequest()
	{
	}

	public ClaimRewardLettersRequest(IReadOnlyList<ulong> lettersIds)
	{
	}
}
