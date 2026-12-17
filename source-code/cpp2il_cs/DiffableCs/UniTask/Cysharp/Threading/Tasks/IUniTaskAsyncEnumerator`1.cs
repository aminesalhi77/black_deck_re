namespace Cysharp.Threading.Tasks;

public interface IUniTaskAsyncEnumerator : IUniTaskAsyncDisposable
{

	[Nullable(1)]
	public T Current
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public T get_Current() { }

	public UniTask<Boolean> MoveNextAsync() { }

}

