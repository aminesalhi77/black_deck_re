namespace BlackDeck;

public interface IConfigAI
{
	IDataAI GetDataAI(ConfigEnums.GameMode mode, bool isBot, string dungeonId = "");

	IDataAI CreateDataAI(ConfigEnums.AIMode mode, float difficulty, float perfectChance, float errorChance);
}
