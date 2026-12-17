namespace Sentry.Internal;

internal static class SampleRandHelper
{

	[NullableContext(1)]
	internal static double GenerateSampleRand(string traceId) { }

	internal static bool IsSampled(double sampleRand, double rate) { }

}

