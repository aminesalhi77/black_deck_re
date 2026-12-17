using System.Collections.Generic;

namespace BlackDeck.Data;

internal class CampaignFinishBattleRequestHandler : DataHandlerBase<CampaignFinishBattleRequest, CampaignFinishBattleResult>
{
	protected override bool HandleRequest(CampaignFinishBattleRequest request, IDataRequestContext context)
	{
		return false;
	}

	private static List<IDataEventBase> WinCampaignBattle(CampaignFinishBattleRequest request, IDataRequestContext context, IReadOnlyList<IDataModelItem> loot, ref bool triggerMission, IGameRandom random, IGameTime time)
	{
		return null;
	}

	private static Dictionary<string, ICardLevelProgress> AddExpToCardsForBattle(CampaignFinishBattleRequest request, List<IDataEventBase> analytics, IDataRequestContext context, ref bool triggerMission, IGameRandom random, IGameTime time, int countExpBonus = 1)
	{
		return null;
	}

	private bool TriggerMission(CampaignFinishBattleRequest request, IDataRequestContext context, int oldStars, IGameRandom random, IGameTime time)
	{
		return false;
	}
}
