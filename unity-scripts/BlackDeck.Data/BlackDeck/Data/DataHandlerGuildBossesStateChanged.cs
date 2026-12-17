namespace BlackDeck.Data;

internal class DataHandlerGuildBossesStateChanged : DataHandlerBase<DataRequestGuildBossesStateChanged, DataResultGuildBossesStateChanged>
{
	protected override bool HandleRequest(DataRequestGuildBossesStateChanged request, IDataRequestContext context)
	{
		return false;
	}

	private void ConvertDamageToChest(DataModelGuildBossDifficulty modelGuildBossDifficulty, bool isKilled, IConfigGuildBossDifficulty configGuildBossDifficulty)
	{
	}
}
