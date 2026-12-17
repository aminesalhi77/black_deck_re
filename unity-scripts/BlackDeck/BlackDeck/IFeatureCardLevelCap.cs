using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureCardLevelCap : IFeature
{
	bool IsUnlock { get; }

	int AlertsCount { get; }

	int CurrentMaxCardLevelCap { get; }

	int NextMaxCardLevelCap { get; }

	IConfigTownHallCardLevelCap NextCardLevelCapConfig { get; }

	event Action OnCardLevelCapUpgraded;

	int GetCurrentMaxCardLevel(IDeckCard deckCard);

	(bool, bool) CanUpgradeLevelCap();

	UniTask UpgradeLevelCap(SourceData source, CancellationToken token);

	void FindLevelUpPoints();
}
