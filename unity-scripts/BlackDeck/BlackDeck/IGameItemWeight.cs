namespace BlackDeck;

public interface IGameItemWeight
{
	float Weight { get; }

	IDataLootConfig Item { get; }

	void SetWeight(float newWeight);
}
