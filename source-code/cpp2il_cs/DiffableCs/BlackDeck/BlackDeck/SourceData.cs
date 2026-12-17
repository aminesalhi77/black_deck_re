namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public struct SourceData
{
	public string Source; //Field offset: 0x0
	public string SourceId; //Field offset: 0x8

	public static SourceData Empty
	{
		 get { } //Length: 124
	}

	public SourceData(string source, string sourceId) { }

	public static SourceData get_Empty() { }

	public string ToMergedString() { }

}

