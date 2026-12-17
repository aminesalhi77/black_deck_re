namespace System.Collections.Generic;

public interface IAsyncEnumerable
{

	public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = null) { }

}

