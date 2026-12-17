using System.Collections;
using System.Collections.Generic;

namespace SRDebugger;

public struct EntryCode(int digit1, int digit2, int digit3, int digit4) : IReadOnlyList<int>, IEnumerable<int>, IEnumerable, IReadOnlyCollection<int>
{
	public readonly int Digit1 = 0;

	public readonly int Digit2 = 0;

	public readonly int Digit3 = 0;

	public readonly int Digit4 = 0;

	public int Count => 0;

	public int this[int index] => 0;

	public IEnumerator<int> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
