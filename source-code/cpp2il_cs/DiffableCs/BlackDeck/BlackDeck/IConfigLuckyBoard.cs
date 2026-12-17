namespace BlackDeck;

[NullableContext(1)]
public interface IConfigLuckyBoard
{

	public IReadOnlyList<Int32> BestRewardSlots
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> get_BestRewardSlots() { }

}

