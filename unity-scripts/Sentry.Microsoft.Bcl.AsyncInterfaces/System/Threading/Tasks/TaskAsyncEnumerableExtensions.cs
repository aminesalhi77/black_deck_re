using System.Runtime.CompilerServices;

namespace System.Threading.Tasks;

internal static class TaskAsyncEnumerableExtensions
{
	public static ConfiguredAsyncDisposable ConfigureAwait(this IAsyncDisposable source, bool continueOnCapturedContext)
	{
		return default;
	}
}
