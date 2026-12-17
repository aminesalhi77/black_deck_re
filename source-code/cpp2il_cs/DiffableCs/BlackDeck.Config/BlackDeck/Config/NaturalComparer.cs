namespace BlackDeck.Config;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class NaturalComparer : Comparer<String>
{
	private readonly Dictionary<String, String[]> table; //Field offset: 0x10

	public NaturalComparer() { }

	public virtual int Compare(string x, string y) { }

	private static int PartCompare(string left, string right) { }

}

