namespace BlackDeck;

public interface IConfigGuildWarLeague
{
	ConfigEnums.GuildWarLeague League { get; }

	int GuildCount { get; }

	int PromotionCount { get; }

	int DemotionCount { get; }

	int PointsMultiplier { get; }
}
