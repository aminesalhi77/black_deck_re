namespace BlackDeck;

public class ClaimRewardCardRequestResult : BaseResult
{
	[Nullable(1)]
	public IReadOnlyList<IDataModelItem> Reward; //Field offset: 0x18

	public ClaimRewardCardRequestResult() { }

}

