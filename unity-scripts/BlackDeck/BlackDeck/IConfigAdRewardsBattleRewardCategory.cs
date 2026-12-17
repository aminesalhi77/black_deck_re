namespace BlackDeck;

public interface IConfigAdRewardsBattleRewardCategory
{
	string Category { get; }

	int MaxDailyRewards { get; }

	int MaxConsecutiveRewards { get; }

	int Cooldown { get; }

	int SkipCooldown { get; }
}
