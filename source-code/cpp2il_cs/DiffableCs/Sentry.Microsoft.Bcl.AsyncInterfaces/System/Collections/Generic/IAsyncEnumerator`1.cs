namespace System.Collections.Generic;

internal interface IAsyncEnumerator : IAsyncDisposable
{

	public T Current
	{
		 get { } //Length: 0
	}

	public T get_Current() { }

	public ValueTask<Boolean> MoveNextAsync() { }

}

