namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class SynchronizedRandomValuesFactory : RandomValuesFactory
{
	private static readonly AsyncLocal<Random> LocalRandom; //Field offset: 0x0

	private static Random Random
	{
		private get { } //Length: 216
	}

	private static SynchronizedRandomValuesFactory() { }

	public SynchronizedRandomValuesFactory() { }

	private static Random get_Random() { }

	public virtual void NextBytes(Byte[] bytes) { }

	public virtual double NextDouble() { }

	public virtual int NextInt(int minValue, int maxValue) { }

}

