namespace BlackDeck.Config;

internal sealed class ConfigGuildRole
{
	[JsonProperty("Role")]
	[SerializeField]
	internal GuildRole role; //Field offset: 0x10
	[JsonProperty("Actions")]
	[Nullable(1)]
	[SerializeField]
	internal List<GuildRoleAction> actions; //Field offset: 0x18

	public ConfigGuildRole() { }

}

