using System.Collections;
using System.Collections.Generic;

namespace Core5.Wrappers;

internal sealed class WrapperEnumerableValues : IEnumerable<object>, IEnumerable
{
	private readonly IEnumerable<Value> _enumerable;

	public WrapperEnumerableValues(IEnumerable<Value> enumerable)
	{
	}

	public IEnumerator<object> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
