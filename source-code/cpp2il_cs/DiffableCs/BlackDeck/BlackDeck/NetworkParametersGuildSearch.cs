namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersGuildSearch : NetworkParametersBase
{
	[JsonProperty("Name")]
	public string Name; //Field offset: 0x88
	[JsonProperty("LangTag")]
	public string LangTag; //Field offset: 0x90
	[JsonProperty("Open")]
	public Nullable<Boolean> Open; //Field offset: 0x98
	[JsonProperty("Limit")]
	public int Limit; //Field offset: 0x9C
	[JsonProperty("Cursor")]
	public string Cursor; //Field offset: 0xA0

	public NetworkParametersGuildSearch() { }

}

