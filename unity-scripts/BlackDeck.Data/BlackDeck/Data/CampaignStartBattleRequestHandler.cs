namespace BlackDeck.Data;

internal class CampaignStartBattleRequestHandler : DataHandlerBase<CampaignStartBattleRequest, CampaignStartBattleResult>
{
	protected override bool HandleRequest(CampaignStartBattleRequest request, IDataRequestContext context)
	{
		return false;
	}
}
