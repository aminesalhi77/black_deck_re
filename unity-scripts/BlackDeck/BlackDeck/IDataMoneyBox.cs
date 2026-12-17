namespace BlackDeck;

public interface IDataMoneyBox
{
	string Id { get; }

	int StartValue { get; }

	int Capacity { get; }

	float CampaignReward { get; }

	float TowerReward { get; }

	float DungeonReward { get; }

	float ArenaReward { get; }
}
