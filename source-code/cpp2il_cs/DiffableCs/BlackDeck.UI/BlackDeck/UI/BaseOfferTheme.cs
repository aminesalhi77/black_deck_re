namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseOfferTheme : BaseElement
{
	protected IFeatureOffers FeatureOffers; //Field offset: 0x30
	protected IDataOfferActive Progress; //Field offset: 0x38
	protected IOfferConfig Config; //Field offset: 0x40
	protected SourceType Source; //Field offset: 0x48

	protected BaseOfferTheme() { }

	public abstract void EnableFlashOfferComponents(bool isEnable) { }

	public abstract float GetOfferHeight(string description) { }

	public virtual void OnCreate() { }

	public abstract void SetRewards(IReadOnlyList<IDataModelItem> rewards) { }

	public void Setup(IDataOfferActive progress, SourceType source) { }

	public void Setup(IOfferConfig config) { }

	protected abstract void SetupConfig() { }

}

