namespace BlackDeck;

public interface IDataModelGuildBossChest
{
	string Chest { get; }

	int Damage { get; }

	GuildBossChestRewardType RewardType { get; }
}
