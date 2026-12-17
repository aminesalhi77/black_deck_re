namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class EnumStringMap
{
	private readonly Dictionary<String, T> _enumsMap; //Field offset: 0x0

	public IReadOnlyDictionary<String, T> Map
	{
		 get { } //Length: 8
	}

	public EnumStringMap`1() { }

	public IReadOnlyDictionary<String, T> get_Map() { }

}

