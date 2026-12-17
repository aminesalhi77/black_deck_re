namespace System;

internal interface IAsyncDisposable
{

	public ValueTask DisposeAsync() { }

}

