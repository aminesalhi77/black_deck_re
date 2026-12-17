using System.Collections.Generic;

namespace BlackDeck.Config;

public class NaturalComparer : Comparer<string>
{
	private readonly Dictionary<string, string[]> table;

	public override int Compare(string x, string y)
	{
		return 0;
	}

	private static int PartCompare(string left, string right)
	{
		return 0;
	}
}
