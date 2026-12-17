using System;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGuildWarShard
{
	[SerializeField]
	[JsonProperty("shard")]
	internal string shard;

	[SerializeField]
	[JsonProperty("version")]
	internal string version;

	[JsonProperty("isDisable")]
	[SerializeField]
	internal bool isDisable;

	[JsonProperty("configGuildWar")]
	[SerializeField]
	internal ConfigGuildWar configGuildWar;
}
