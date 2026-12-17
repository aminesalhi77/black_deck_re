using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AntiCheatConfig", menuName = "ScriptableObject/AntiCheat/AntiCheatConfig")]
public class AntiCheatConfig : BaseConfig, IAntiCheatConfig, IAutoConfigurable, IConfigServer
{
	[JsonProperty("Groups")]
	[SerializeField]
	internal List<AntiCheatGroupConfig> groups;

	public void UpdateConfig(bool strict)
	{
	}

	public JToken GetServerJson()
	{
		return null;
	}
}
