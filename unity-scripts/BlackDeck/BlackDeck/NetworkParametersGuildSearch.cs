using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildSearch : NetworkParametersBase
{
	[JsonProperty("Name")]
	public string Name;

	[JsonProperty("LangTag")]
	public string LangTag;

	[JsonProperty("Open")]
	public bool? Open;

	[JsonProperty("Limit")]
	public int Limit;

	[JsonProperty("Cursor")]
	public string Cursor;
}
