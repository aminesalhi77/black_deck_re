namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigDecks", menuName = "ScriptableObject/ConfigDecks", order = 104)]
public class ConfigDecks : BaseConfig, IConfigDecks, IConfigServer
{
	[JsonProperty("decks")]
	[Nullable(1)]
	[SerializeField]
	internal List<String> decks; //Field offset: 0x18
	[JsonIgnore]
	[SerializeField]
	internal bool isGodDeckFull; //Field offset: 0x20

	[JsonIgnore]
	public override bool IsGodDeckFull
	{
		 get { } //Length: 8
	}

	public ConfigDecks() { }

	public override bool get_IsGodDeckFull() { }

	[NullableContext(1)]
	public override JToken GetServerJson() { }

}

