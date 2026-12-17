using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal sealed class ConfigGuildRole
{
	[SerializeField]
	[JsonProperty("Role")]
	internal GuildRole role;

	[SerializeField]
	[JsonProperty("Actions")]
	internal List<ConfigEnums.GuildRoleAction> actions;
}
