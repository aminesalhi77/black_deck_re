using System.Collections.Generic;
using BlackDeck.Data;

namespace BlackDeck;

internal static class DataHandlerArenaUtils
{
	private static int _counterBot;

	public static int GenerateDeckPower(IDataRequestContext context, int targetCups)
	{
		return 0;
	}

	public static string GenerateName(IReadOnlyList<string> enemies, IReadOnlyList<string> possibleNames, IGameRandom random)
	{
		return null;
	}

	public static DataModelArenaPlayer GenerateBot(IDataRequestContext context, int targetCups, IGameRandom random, string presetDeckJson = null)
	{
		return null;
	}

	private static List<DataModelCard> GenerateDeckFromJson(string presetDeckJson)
	{
		return null;
	}

	private static int ClosestPower(IDataRequestContext context, BigNumber power)
	{
		return 0;
	}

	public static void ValidateLeaderboard(DataPlayer player)
	{
	}

	public static List<DataModelCard> GenerateDeck(IDataRequestContext context, int playerCups, int targetCups, int deckPower, IGameRandom random)
	{
		return null;
	}

	public static DataTypes.Leagues GetLeague(DataPlayer player, IConfig contextConfig)
	{
		return DataTypes.Leagues.Unknown;
	}
}
