namespace Sentry.Internal.Extensions;

[Extension]
internal static class DisposableExtensions
{

	[Extension]
	[NullableContext(1)]
	public static void DisposeAll(IEnumerable<IDisposable> disposables) { }

}

