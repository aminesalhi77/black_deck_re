namespace BlackDeck.Data;

internal class CheatCompleteDungeonRequestHandler : DataHandlerBase<CheatCompleteDungeonRequest, CheatCompleteDungeonResult>
{
	protected override bool HandleRequest(CheatCompleteDungeonRequest request, IDataRequestContext context)
	{
		return false;
	}

	private DataModelProgressDungeonStage GetStage(ConfigEnums.CampaignStatus status, int wins)
	{
		return null;
	}
}
