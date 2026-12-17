namespace BlackDeck;

public struct SourceData(string source, string sourceId)
{
	public string Source = null;

	public string SourceId = null;

	public static SourceData Empty => default;

	public string ToMergedString()
	{
		return null;
	}
}
