using System.Collections.Generic;

namespace BlackDeck.Data;

public static class DataBattleUtils
{
	public static List<DataModelItem> CampaignStartBattle(IDataRequestContext context, int difficulty, int level, bool useStamina, int battlesCounter, List<IDataEventBase> events, IGameRandom random, IGameTime time)
	{
		return null;
	}

	public static List<DataModelItem> DungeonsStartBattle(IDataRequestContext context, string dungeonID, int dungeonLevel, int battlesCounter, List<IDataEventBase> events, IGameRandom random, IGameTime time)
	{
		return null;
	}
}
