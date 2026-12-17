namespace Cysharp.Threading.Tasks;

public interface IResolvePromise<T> where T : notnull
{
	bool TrySetResult(T value);
}
