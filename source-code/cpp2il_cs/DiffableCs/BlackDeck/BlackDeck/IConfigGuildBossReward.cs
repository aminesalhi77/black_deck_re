namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildBossReward
{

	public string ChestGood
	{
		 get { } //Length: 0
	}

	public string ChestMax
	{
		 get { } //Length: 0
	}

	public string ChestMin
	{
		 get { } //Length: 0
	}

	public string ChestNormal
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> Chests
	{
		 get { } //Length: 0
	}

	public int ScoreGood
	{
		 get { } //Length: 0
	}

	public int ScoreMax
	{
		 get { } //Length: 0
	}

	public int ScoreMin
	{
		 get { } //Length: 0
	}

	public int ScoreNormal
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> Scores
	{
		 get { } //Length: 0
	}

	public string get_ChestGood() { }

	public string get_ChestMax() { }

	public string get_ChestMin() { }

	public string get_ChestNormal() { }

	public IReadOnlyList<String> get_Chests() { }

	public int get_ScoreGood() { }

	public int get_ScoreMax() { }

	public int get_ScoreMin() { }

	public int get_ScoreNormal() { }

	public IReadOnlyList<Int32> get_Scores() { }

	public string GetChest(long score) { }

}

