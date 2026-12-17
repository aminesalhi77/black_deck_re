using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureFoil : IFeature
{
	bool IsCardSupportFoil(IDeckCard card);

	void OpenFoilCardWindow(IDeckCard deckCard);

	UniTask UpgradeFoil(IDeckCard dataDeckCard, int totalPrice, int nextFoilLevel, bool isMaxUpgrade, CancellationToken token);

	UniTask ResetFoil(IDeckCard dataDeckCard, SourceData source, CancellationToken token);

	(int, int) GetPossibleFoilUpgrades(IDeckCard deckCard, bool isMaxLevelUpgrade);

	int GetFoilPrice(IDeckCard deckCard);

	bool IsUpgradeNotification(IDeckCard deckCard);
}
