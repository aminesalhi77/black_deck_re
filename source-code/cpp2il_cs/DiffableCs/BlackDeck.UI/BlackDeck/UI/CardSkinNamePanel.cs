namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinNamePanel : BaseElement
{
	private const string NameFormat = "<color=#{0}><sprite name="HangerIcon" color=#{0}> {1}"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x30
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x38

	public CardSkinNamePanel() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigCardSkin cardSkin) { }

	public void SetupEmpty() { }

}

