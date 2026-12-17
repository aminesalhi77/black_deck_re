namespace Grpc.Net.Client.Internal;

internal interface IRandomGenerator
{
	int Next(int minValue, int maxValue);
}
