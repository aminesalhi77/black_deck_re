using System;

namespace BlackDeck;

public readonly struct WhenEachResult<T> where T : notnull
{
	public T Result { get; } = default;

	public Exception? Exception { get; } = null;

	public bool IsCompletedSuccessfully => false;

	public bool IsFaulted => false;

	public WhenEachResult(T result)
	{
	}

	public WhenEachResult(Exception exception)
	{
	}

	public void TryThrow()
	{
	}

	public T GetResult()
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}
}
