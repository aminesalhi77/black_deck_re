using System.Collections;
using System.Collections.Generic;

namespace Core5.Wrappers;

public sealed class WrapperEnumerableKeys : IEnumerable<string>, IEnumerable
{
	private readonly IEnumerable<uint> _enumerable;

	public WrapperEnumerableKeys(IEnumerable<uint> enumerable)
	{
	}

	public IEnumerator<string> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
