using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataMissionConditions
{
	private readonly Dictionary<string, int> _numbers;

	private readonly Dictionary<string, string> _strings;

	private readonly Dictionary<string, IReadOnlyList<string>> _stringsCollection;

	public IReadOnlyDictionary<string, int> Numbers => null;

	public IReadOnlyDictionary<string, string> Strings => null;

	public IReadOnlyDictionary<string, IReadOnlyList<string>> StringsCollection => null;

	public bool HasKey(string key)
	{
		return false;
	}

	public void AddNumber(string key, int valueNumber)
	{
	}

	public void AddString(string key, string valueString)
	{
	}

	public void AddStringsCollection(string key, IReadOnlyList<string> valueStrings)
	{
	}
}
