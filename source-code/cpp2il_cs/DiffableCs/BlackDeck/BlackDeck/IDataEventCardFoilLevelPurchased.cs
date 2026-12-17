namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventCardFoilLevelPurchased : IDataEventBase, IEventBase
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public bool IsMaxUpgrade
	{
		 get { } //Length: 0
	}

	public int LevelsCount
	{
		 get { } //Length: 0
	}

	public string Source
	{
		 get { } //Length: 0
	}

	public int TotalPrice
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public bool get_IsMaxUpgrade() { }

	public int get_LevelsCount() { }

	public string get_Source() { }

	public int get_TotalPrice() { }

}

