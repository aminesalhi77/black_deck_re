namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class LocalJsonConfigParser
{

	public LocalJsonConfigParser() { }

	public Dictionary<String, Dictionary`2<UInt32, JObject>> ReadAll(IEnumerable<String> files) { }

	public JObject ReadJson(string json) { }

	private JToken ReplaceRefs(JToken token) { }

}

