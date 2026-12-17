namespace BlackDeck;

public interface IGameRandom
{
	float Value { get; }

	int Range(int minInclude, int maxExclude);

	float Range(float minInclude, float maxExclude);

	double Next();

	int Next(int maxValue);
}
