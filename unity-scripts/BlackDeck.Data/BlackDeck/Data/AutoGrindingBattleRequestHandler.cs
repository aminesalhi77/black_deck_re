namespace BlackDeck.Data;

internal class AutoGrindingBattleRequestHandler : DataHandlerBase<AutoGrindingBattleRequest, AutoGrindingBattleResult>
{
	protected override bool HandleRequest(AutoGrindingBattleRequest request, IDataRequestContext context)
	{
		return false;
	}
}
