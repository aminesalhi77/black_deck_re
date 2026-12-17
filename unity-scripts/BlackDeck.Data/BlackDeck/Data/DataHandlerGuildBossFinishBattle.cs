using System.Collections.Generic;

namespace BlackDeck.Data;

internal sealed class DataHandlerGuildBossFinishBattle : DataHandlerBase<DataRequestGuildBossFinishBattle, DataResultGuildBossFinishBattle>
{
	protected override bool HandleRequest(DataRequestGuildBossFinishBattle request, IDataRequestContext context)
	{
		return false;
	}

	private static Dictionary<string, ICardLevelProgress> AddExpToCardsForBattle(DataRequestGuildBossFinishBattle request, IConfigGuildBossDifficulty bossDifficultyConfig, IDataRequestContext context, ref bool missionTrigger, IGameRandom random, IGameTime time)
	{
		return null;
	}
}
