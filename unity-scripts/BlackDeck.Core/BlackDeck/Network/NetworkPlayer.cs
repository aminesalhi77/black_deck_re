using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace BlackDeck.Network;

[Serializable]
public class NetworkPlayer
{
	[Serializable]
	public sealed class PlayerCredentials
	{
		[JsonProperty("type")]
		public ConfigEnums.LoginProviderType Type { get; private set; }

		[JsonProperty("token")]
		public string Token { get; private set; }

		public PlayerCredentials(ConfigEnums.LoginProviderType type, [NotNull] string token)
		{
		}
	}

	[JsonProperty("id")]
	public string Id { get; protected set; }

	[JsonProperty("has_link")]
	public bool HasLink { get; protected set; }

	[JsonProperty("alternative_id")]
	public string AlternativeId { get; protected set; }

	[JsonProperty("alternative_token")]
	public string AlternativeToken { get; protected set; }

	[JsonProperty("display_name")]
	public string DisplayName { get; set; }

	[JsonProperty("avatar")]
	public string Avatar { get; set; }

	[JsonProperty("time_create")]
	public DateTime TimeCreate { get; protected set; }

	[JsonProperty("time_update")]
	public DateTime TimeUpdate { get; protected set; }

	[JsonProperty("statistics")]
	public Dictionary<string, long> Statistics { get; protected set; }

	[JsonProperty("credentials")]
	public List<PlayerCredentials> Credentials { get; protected set; }

	[JsonIgnore]
	public bool IsSafe => false;

	[JsonProperty("alternative_delete")]
	public bool AlternativeDelete { get; protected set; }

	[CanBeNull]
	[Pure]
	public PlayerCredentials GetCredentials(ConfigEnums.LoginProviderType type)
	{
		return null;
	}

	[Pure]
	public long GetStatistics(string statisticName, long defaultValue)
	{
		return 0L;
	}

	public override string ToString()
	{
		return null;
	}
}
