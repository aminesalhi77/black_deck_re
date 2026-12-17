namespace BlackDeck.Data;

internal class GameRandom : IGameRandom
{
	[Nullable(1)]
	private readonly Random _random; //Field offset: 0x10

	public override float Value
	{
		 get { } //Length: 40
	}

	public GameRandom() { }

	public GameRandom(int seed) { }

	public override float get_Value() { }

	public override double Next() { }

	public override int Next(int maxValue) { }

	public override int Range(int minInclude, int maxExclude) { }

	public override float Range(float minInclude, float maxExclude) { }

}

