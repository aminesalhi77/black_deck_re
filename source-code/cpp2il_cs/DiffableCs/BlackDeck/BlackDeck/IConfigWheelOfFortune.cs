namespace BlackDeck;

[NullableContext(1)]
public interface IConfigWheelOfFortune
{

	public Int32[] FirstGoldRewards
	{
		 get { } //Length: 0
	}

	public Int32[] FirstSilverRewards
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigWheelOfFortuneItem> GoldRewards
	{
		 get { } //Length: 0
	}

	public int GoldSpinPrice
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigWheelOfFortuneItem> SilverRewards
	{
		 get { } //Length: 0
	}

	public Int32[] get_FirstGoldRewards() { }

	public Int32[] get_FirstSilverRewards() { }

	public IReadOnlyList<IConfigWheelOfFortuneItem> get_GoldRewards() { }

	public int get_GoldSpinPrice() { }

	public IReadOnlyList<IConfigWheelOfFortuneItem> get_SilverRewards() { }

}

