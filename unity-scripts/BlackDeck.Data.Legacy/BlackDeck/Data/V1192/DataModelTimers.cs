using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelTimers
{
	[JsonProperty("Timers")]
	public Dictionary<TimersType, long> Timers;

	[JsonProperty("Resources")]
	public Dictionary<ConfigEnums.ResourceType, long> Resources;

	[JsonProperty("TemporaryResources")]
	public Dictionary<ConfigEnums.ResourceType, long> TemporaryResources;

	public DateTime GetTimer(TimersType key)
	{
		return default;
	}

	public void SetTimer(TimersType key, DateTime value)
	{
	}

	public DateTime GetResource(ConfigEnums.ResourceType key)
	{
		return default;
	}

	public DateTime GetTempResource(ConfigEnums.ResourceType key)
	{
		return default;
	}
}
