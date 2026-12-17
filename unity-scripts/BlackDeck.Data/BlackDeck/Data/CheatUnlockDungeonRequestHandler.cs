namespace BlackDeck.Data;

internal class CheatUnlockDungeonRequestHandler : DataHandlerBase<CheatUnlockDungeonRequest, CheatUnlockDungeonResult>
{
	protected override bool HandleRequest(CheatUnlockDungeonRequest request, IDataRequestContext context)
	{
		return false;
	}
}
