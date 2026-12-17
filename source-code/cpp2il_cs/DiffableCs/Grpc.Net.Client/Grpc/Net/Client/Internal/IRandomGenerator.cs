namespace Grpc.Net.Client.Internal;

internal interface IRandomGenerator
{

	public int Next(int minValue, int maxValue) { }

}

