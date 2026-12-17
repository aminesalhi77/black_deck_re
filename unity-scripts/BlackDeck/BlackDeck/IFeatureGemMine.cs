using System;

namespace BlackDeck;

public interface IFeatureGemMine : IFeature
{
	event Action OnUpgraded;

	int GetLevel();

	int GetMaxLevel();

	TimeSpan GetRegenTime();

	TimeSpan GetRegenTimeAfterUpgrade();

	TimeSpan GetLeftTimeForGem();

	int GetGemMineCount();

	int GetCapacity();

	int GetCapacityAfterUpgrade();

	bool CheckUpgrade();

	int GetUpgradePrice();

	void Upgrade();

	void Collect();
}
