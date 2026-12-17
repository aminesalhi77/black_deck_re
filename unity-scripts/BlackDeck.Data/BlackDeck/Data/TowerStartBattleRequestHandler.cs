namespace BlackDeck.Data;

internal class TowerStartBattleRequestHandler : DataHandlerBase<TowerStartBattleRequest, TowerStartBattleResult>
{
	protected override bool HandleRequest(TowerStartBattleRequest request, IDataRequestContext context)
	{
		return false;
	}
}
