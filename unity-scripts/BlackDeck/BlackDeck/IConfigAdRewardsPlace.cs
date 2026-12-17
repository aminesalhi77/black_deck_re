namespace BlackDeck;

public interface IConfigAdRewardsPlace
{
	string PlaceId { get; }

	bool IsActive { get; }

	int VideoCount { get; }

	int RewardParam { get; }

	int ExtraParam { get; }
}
