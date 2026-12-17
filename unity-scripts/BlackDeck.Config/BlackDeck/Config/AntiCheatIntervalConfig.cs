using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AntiCheatIntervalConfig", menuName = "ScriptableObject/AntiCheat/AntiCheatIntervalConfig")]
public class AntiCheatIntervalConfig : BaseConfig, IAntiCheatIntervalConfig, IAutoConfigurable
{
	[SerializeField]
	[JsonProperty("Items")]
	internal List<ItemMap> items;

	public void UpdateConfig(bool strict)
	{
	}
}
