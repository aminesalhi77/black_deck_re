using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace BlackDeck.Config;

public class LocalJsonConfigParser
{
	public Dictionary<string, Dictionary<uint, JObject>> ReadAll(IEnumerable<string> files)
	{
		return null;
	}

	public JObject ReadJson(string json)
	{
		return null;
	}

	private JToken ReplaceRefs(JToken token)
	{
		return null;
	}
}
