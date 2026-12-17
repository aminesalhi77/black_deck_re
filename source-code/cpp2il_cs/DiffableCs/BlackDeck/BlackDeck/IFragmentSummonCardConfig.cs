namespace BlackDeck;

[NullableContext(1)]
public interface IFragmentSummonCardConfig
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public int InRarityPool
	{
		 get { } //Length: 0
	}

	public bool IsEmptyShardSources
	{
		 get { } //Length: 0
	}

	public int Limit
	{
		 get { } //Length: 0
	}

	public int Rank
	{
		 get { } //Length: 0
	}

	public int ShardPrice
	{
		 get { } //Length: 0
	}

	public string ShardSources
	{
		 get { } //Length: 0
	}

	public int Tradable
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public int get_InRarityPool() { }

	public bool get_IsEmptyShardSources() { }

	public int get_Limit() { }

	public int get_Rank() { }

	public int get_ShardPrice() { }

	public string get_ShardSources() { }

	public int get_Tradable() { }

}

