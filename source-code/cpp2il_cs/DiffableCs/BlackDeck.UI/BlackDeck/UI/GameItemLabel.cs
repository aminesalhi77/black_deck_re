namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GameItemLabel : BaseElement
{
	[SerializeField]
	private TMP_Text label; //Field offset: 0x30
	private ILocalization _localization; //Field offset: 0x38
	private IModuleConfigCards _cards; //Field offset: 0x40
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x48
	private IFeaturePackage _featurePackage; //Field offset: 0x50
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x58

	public GameItemLabel() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(IDataModelItem item) { }

	public void Setup(ILootPackage package) { }

	public void Setup(IConfigCard card) { }

}

