namespace BlackDeck;

public class GuildWarDay
{
	public ConfigEnums.DayOfWeek DayOfWeek { get; }

	public string GuildWarId { get; }

	public string EmptyGuildWarId { get; }

	public bool IsWarPossible { get; }

	public GuildWarDay(ConfigEnums.DayOfWeek dayOfWeek, string guildWarId, string emptyGuildWarId, bool isWarPossible)
	{
	}
}
