namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataMissionConditions
{
	private readonly Dictionary<String, Int32> _numbers; //Field offset: 0x10
	private readonly Dictionary<String, String> _strings; //Field offset: 0x18
	private readonly Dictionary<String, IReadOnlyList`1<String>> _stringsCollection; //Field offset: 0x20

	public IReadOnlyDictionary<String, Int32> Numbers
	{
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<String, String> Strings
	{
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<String, IReadOnlyList`1<String>> StringsCollection
	{
		 get { } //Length: 8
	}

	public DataMissionConditions() { }

	public void AddNumber(string key, int valueNumber) { }

	public void AddString(string key, string valueString) { }

	public void AddStringsCollection(string key, IReadOnlyList<String> valueStrings) { }

	public IReadOnlyDictionary<String, Int32> get_Numbers() { }

	public IReadOnlyDictionary<String, String> get_Strings() { }

	public IReadOnlyDictionary<String, IReadOnlyList`1<String>> get_StringsCollection() { }

	public bool HasKey(string key) { }

}

