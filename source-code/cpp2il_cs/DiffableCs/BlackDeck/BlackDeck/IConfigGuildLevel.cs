namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildLevel
{

	public IReadOnlyList<IConfigGuildLevelData> ConfigGuildLevelDatas
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGuildLevelData> get_ConfigGuildLevelDatas() { }

	public int GetCurrentLevelExp(int currentLevel) { }

	public int GetGuildLevel(int currentExp) { }

	public int GetMaxExp() { }

	public int GetNextLevelExp(int currentLevel) { }

	public bool IsMaxGuildLevel(int currentLevel) { }

}

