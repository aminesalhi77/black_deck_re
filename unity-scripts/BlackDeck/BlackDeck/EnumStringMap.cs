using System;
using System.Collections.Generic;

namespace BlackDeck;

public class EnumStringMap<T> where T : notnull, Enum
{
	private readonly Dictionary<string, T> _enumsMap;

	public IReadOnlyDictionary<string, T> Map => null;
}
