namespace BlackDeck;

public sealed class CampaignStartBattleResult : BaseResult
{
	[Nullable(1)]
	public IReadOnlyList<IDataModelItem> Reward; //Field offset: 0x18

	public CampaignStartBattleResult() { }

}

