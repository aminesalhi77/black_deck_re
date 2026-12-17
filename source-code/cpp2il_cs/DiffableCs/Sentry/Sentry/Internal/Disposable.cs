namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class Disposable : IDisposable
{
	private readonly Action _dispose; //Field offset: 0x10

	public Disposable(Action dispose) { }

	public static IDisposable Create(Action dispose) { }

	public override void Dispose() { }

}

