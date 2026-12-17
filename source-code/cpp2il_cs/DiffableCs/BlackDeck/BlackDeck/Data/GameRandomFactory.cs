namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public static class GameRandomFactory
{

	public static IGameRandom Create(int seed) { }

	public static IGameRandom Create() { }

	public static int GenerateRandomSeed() { }

}

