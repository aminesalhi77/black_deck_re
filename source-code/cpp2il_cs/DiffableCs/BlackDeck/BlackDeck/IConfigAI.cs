namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAI
{

	public IDataAI CreateDataAI(AIMode mode, float difficulty, float perfectChance, float errorChance) { }

	public IDataAI GetDataAI(GameMode mode, bool isBot, string dungeonId = "") { }

}

