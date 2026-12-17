namespace BlackDeck;

[NullableContext(1)]
public interface IArenaPresetConfig
{

	public int PresetBattlesCount
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> PresetDecksJson
	{
		 get { } //Length: 0
	}

	public int get_PresetBattlesCount() { }

	public IReadOnlyList<String> get_PresetDecksJson() { }

}

