namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardEvolveWindow : BaseCardUpgradeWindow
{
	[SerializeField]
	private GameObject converterState; //Field offset: 0x188
	private IFeatureCardEvolve _featureCardEvolve; //Field offset: 0x190
	private IFeatureRank _featureRank; //Field offset: 0x198

	public CardEvolveWindow() { }

	private void OnCardEvolve(IDataEventCardEvolve dataEventCardEvolve) { }

	public void OnFoodConverterButtonClicked() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

