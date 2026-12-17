namespace Grpc.Net.Client.Internal;

internal sealed class RandomGenerator : IRandomGenerator
{
	[Nullable(1)]
	private readonly Random _random; //Field offset: 0x10

	public RandomGenerator() { }

	public override int Next(int minValue, int maxValue) { }

}

