namespace BlackDeck;

[NullableContext(1)]
public interface IGameItemWeight
{

	public IDataLootConfig Item
	{
		 get { } //Length: 0
	}

	public float Weight
	{
		 get { } //Length: 0
	}

	public IDataLootConfig get_Item() { }

	public float get_Weight() { }

	public void SetWeight(float newWeight) { }

}

