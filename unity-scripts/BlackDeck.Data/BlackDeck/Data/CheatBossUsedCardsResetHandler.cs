namespace BlackDeck.Data;

internal sealed class CheatBossUsedCardsResetHandler : DataHandlerBase<CheatBossUsedCardsResetRequest, CheatBossUsedCardsResetResult>
{
	protected override bool HandleRequest(CheatBossUsedCardsResetRequest request, IDataRequestContext context)
	{
		return false;
	}
}
