using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigDecks", menuName = "ScriptableObject/ConfigDecks", order = 104)]
public class ConfigDecks : BaseConfig, IConfigDecks, IConfigServer
{
	[JsonProperty("decks")]
	[SerializeField]
	internal List<string> decks;

	[JsonIgnore]
	[SerializeField]
	internal bool isGodDeckFull;

	[JsonIgnore]
	public bool IsGodDeckFull => false;

	public JToken GetServerJson()
	{
		return null;
	}
}
