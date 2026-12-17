using System;

namespace Grpc.Net.Client.Internal;

internal sealed class RandomGenerator : IRandomGenerator
{
	private readonly Random _random;

	public int Next(int minValue, int maxValue)
	{
		return 0;
	}
}
