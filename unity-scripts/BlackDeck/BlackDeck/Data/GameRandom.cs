using System;

namespace BlackDeck.Data;

internal class GameRandom : IGameRandom
{
	private readonly Random _random;

	public float Value => 0f;

	public GameRandom()
	{
	}

	public GameRandom(int seed)
	{
	}

	public int Range(int minInclude, int maxExclude)
	{
		return 0;
	}

	public float Range(float minInclude, float maxExclude)
	{
		return 0f;
	}

	public double Next()
	{
		return 0.0;
	}

	public int Next(int maxValue)
	{
		return 0;
	}
}
