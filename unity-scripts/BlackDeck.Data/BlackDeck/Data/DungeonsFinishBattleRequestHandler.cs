using System.Collections.Generic;

namespace BlackDeck.Data;

internal class DungeonsFinishBattleRequestHandler : DataHandlerBase<DungeonsFinishBattleRequest, DungeonsFinishBattleResult>
{
	protected override bool HandleRequest(DungeonsFinishBattleRequest request, IDataRequestContext context)
	{
		return false;
	}

	internal static Dictionary<string, ICardLevelProgress> AddExpToCardsForBattle(DungeonsFinishBattleRequest request, IDataRequestContext context, ref bool missionTrigger, bool isNoExp, IGameRandom random, IGameTime time)
	{
		return null;
	}

	private bool TriggerMission(DungeonsFinishBattleRequest request, IDataRequestContext context, IGameRandom random, IGameTime time)
	{
		return false;
	}
}
