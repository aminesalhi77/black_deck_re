namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardTraitifyWindow : BaseCardUpgradeWindow
{
	private IFeatureCardTraits _featureCardTraits; //Field offset: 0x188
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x190
	private IFeatureTutorial _featureTutorial; //Field offset: 0x198

	public CardTraitifyWindow() { }

	private void OnCardTraitify(IDataEventCardTraitify dataEventCardTraitify) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

