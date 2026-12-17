namespace System.Collections.Generic;

internal interface IAsyncEnumerable
{

	public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = null) { }

}

