namespace Sentry.Internal;

internal abstract class RandomValuesFactory
{

	protected RandomValuesFactory() { }

	public bool NextBool(double rate) { }

	[NullableContext(1)]
	public abstract void NextBytes(Byte[] bytes) { }

	public abstract double NextDouble() { }

	public abstract int NextInt(int minValue, int maxValue) { }

}

