namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAdRewardsBattleRewardLoot
{

	public string Category
	{
		 get { } //Length: 0
	}

	public IDataLootConfig Loot
	{
		 get { } //Length: 0
	}

	public string PlaceId
	{
		 get { } //Length: 0
	}

	public string Tag
	{
		 get { } //Length: 0
	}

	public string get_Category() { }

	public IDataLootConfig get_Loot() { }

	public string get_PlaceId() { }

	public string get_Tag() { }

}

