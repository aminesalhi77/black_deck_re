namespace BlackDeck;

[NullableContext(1)]
public interface IConfigItemGenerationDefinition
{

	public string Id
	{
		 get { } //Length: 0
	}

	public string PrimaryStatKey
	{
		 get { } //Length: 0
	}

	public string RankKey
	{
		 get { } //Length: 0
	}

	public string RarityKey
	{
		 get { } //Length: 0
	}

	public string SetIdKey
	{
		 get { } //Length: 0
	}

	public string SlotKey
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> Stats
	{
		 get { } //Length: 0
	}

	public string get_Id() { }

	public string get_PrimaryStatKey() { }

	public string get_RankKey() { }

	public string get_RarityKey() { }

	public string get_SetIdKey() { }

	public string get_SlotKey() { }

	public IReadOnlyList<String> get_Stats() { }

}

