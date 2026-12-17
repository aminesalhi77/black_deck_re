namespace Cysharp.Threading.Tasks;

[NullableContext(1)]
public interface IUniTaskAsyncEnumerable
{

	public IUniTaskAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = null) { }

}

