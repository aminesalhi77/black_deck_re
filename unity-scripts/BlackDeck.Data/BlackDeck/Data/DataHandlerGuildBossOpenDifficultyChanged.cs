namespace BlackDeck.Data;

internal sealed class DataHandlerGuildBossOpenDifficultyChanged : DataHandlerBase<DataRequestGuildBossOpenDifficultyChanged, DataResultGuildBossOpenDifficultyChanged>
{
	protected override bool HandleRequest(DataRequestGuildBossOpenDifficultyChanged request, IDataRequestContext context)
	{
		return false;
	}
}
