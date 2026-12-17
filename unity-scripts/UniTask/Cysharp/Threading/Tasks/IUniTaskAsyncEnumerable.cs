using System.Threading;

namespace Cysharp.Threading.Tasks;

public interface IUniTaskAsyncEnumerable<out T> where T : notnull
{
	IUniTaskAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default(CancellationToken));
}
