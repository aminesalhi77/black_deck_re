using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Sentry.Internal;

internal class ConcurrentQueueLite<T> where T : notnull
{
	private readonly List<T> _queue;

	public int Count => 0;

	public bool IsEmpty => false;

	public void Enqueue(T item)
	{
	}

	public bool TryDequeue([NotNullWhen(true)] out T? item)
	{
		item = default;
		return false;
	}

	public bool TryPeek([NotNullWhen(true)] out T? item)
	{
		item = default;
		return false;
	}
}
