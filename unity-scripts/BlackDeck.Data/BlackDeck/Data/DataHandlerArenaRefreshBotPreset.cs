namespace BlackDeck.Data;

internal class DataHandlerArenaRefreshBotPreset : DataHandlerBase<DataRequestArenaRefreshBotPreset, DataResultArenaRefreshBotPreset>
{
	protected override bool HandleRequest(DataRequestArenaRefreshBotPreset request, IDataRequestContext context)
	{
		return false;
	}

	private void GeneratePresetEnemies(DataRequestArenaRefreshBotPreset request, IDataRequestContext context, DataRootModelArena playerArena, IGameRandom random)
	{
	}
}
