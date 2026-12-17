namespace System.Collections.Generic;

public interface IAsyncEnumerator : IAsyncDisposable
{

	public T Current
	{
		 get { } //Length: 0
	}

	public T get_Current() { }

	public ValueTask<Boolean> MoveNextAsync() { }

}

