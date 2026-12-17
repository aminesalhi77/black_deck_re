namespace BlackDeck;

public interface IFeatureCardClasses : IFeature
{

	public int GetAlertsCount() { }

	[NullableContext(1)]
	public string GetLocalizedCardClass(CardClassType cardClass) { }

	public bool IsCanBuyUpgrade(int level) { }

	public UniTask RequestCardClassUpgrade(SourceData source, CardClassType cardClass, CancellationToken token) { }

}

