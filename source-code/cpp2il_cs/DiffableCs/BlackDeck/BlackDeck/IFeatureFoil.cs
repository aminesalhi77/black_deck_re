namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureFoil : IFeature
{

	public int GetFoilPrice(IDeckCard deckCard) { }

	[NullableContext(0)]
	public ValueTuple<Int32, Int32> GetPossibleFoilUpgrades(IDeckCard deckCard, bool isMaxLevelUpgrade) { }

	public bool IsCardSupportFoil(IDeckCard card) { }

	public bool IsUpgradeNotification(IDeckCard deckCard) { }

	public void OpenFoilCardWindow(IDeckCard deckCard) { }

	public UniTask ResetFoil(IDeckCard dataDeckCard, SourceData source, CancellationToken token) { }

	public UniTask UpgradeFoil(IDeckCard dataDeckCard, int totalPrice, int nextFoilLevel, bool isMaxUpgrade, CancellationToken token) { }

}

