using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigBeta", menuName = "ScriptableObject/ConfigBeta", order = 104)]
public class ConfigBeta : BaseConfig, IConfigBeta, IConfigServer, IAutoConfigurable
{
	[SerializeField]
	[JsonProperty("is_beta_available")]
	internal bool isBetaAvailable;

	[JsonProperty("beta_available_version")]
	[SerializeField]
	internal string betaAvailableVersion;

	[SerializeField]
	[JsonProperty("device_ids")]
	internal List<string> deviceIds;

	public JToken GetServerJson()
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
