namespace BlackDeck;

public interface IDataModelGuildWarDailyReward
{
	string WarId { get; }

	bool IsClaimed { get; }

	string GuildId { get; }

	long StartTimeTicks { get; }
}
