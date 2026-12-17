namespace BlackDeck;

public interface IConfigAdRewardsBattleRewardLoot
{
	string PlaceId { get; }

	string Category { get; }

	string Tag { get; }

	IDataLootConfig Loot { get; }
}
