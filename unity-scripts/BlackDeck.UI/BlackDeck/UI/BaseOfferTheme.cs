using System.Collections.Generic;

namespace BlackDeck.UI;

public abstract class BaseOfferTheme : BaseElement
{
	protected IFeatureOffers FeatureOffers;

	protected IDataOfferActive Progress;

	protected IOfferConfig Config;

	protected DataTypes.SourceType Source;

	public override void OnCreate()
	{
	}

	public void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public void Setup(IOfferConfig config)
	{
	}

	public abstract void EnableFlashOfferComponents(bool isEnable);

	protected abstract void SetupConfig();

	public abstract void SetRewards(IReadOnlyList<IDataModelItem> rewards);

	public abstract float GetOfferHeight(string description);
}
