namespace BlackDeck.Data;

internal class TownHallUpgradeRequestHandler : DataHandlerBase<TownHallUpgradeRequest, TownHallUpgradeResult>
{
	protected override bool HandleRequest(TownHallUpgradeRequest upgradeRequest, IDataRequestContext context)
	{
		return false;
	}
}
