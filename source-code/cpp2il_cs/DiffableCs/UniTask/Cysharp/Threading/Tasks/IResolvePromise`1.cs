namespace Cysharp.Threading.Tasks;

[NullableContext(1)]
public interface IResolvePromise
{

	public bool TrySetResult(T value) { }

}

