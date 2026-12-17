namespace System.Threading.Tasks;

[Extension]
internal static class TaskAsyncEnumerableExtensions
{

	[Extension]
	public static ConfiguredAsyncDisposable ConfigureAwait(IAsyncDisposable source, bool continueOnCapturedContext) { }

}

