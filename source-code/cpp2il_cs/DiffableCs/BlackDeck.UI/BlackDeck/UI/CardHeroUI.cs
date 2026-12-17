namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[PoolIgnore]
public class CardHeroUI : CardUI
{
	[SerializeField]
	private CanvasGroup normalState; //Field offset: 0x278
	[SerializeField]
	private CanvasGroup noSkillState; //Field offset: 0x280
	[SerializeField]
	private TMP_Text skillDescriptionText; //Field offset: 0x288
	private IFeatureCardInfo _featureCardInfo; //Field offset: 0x290

	public CardHeroUI() { }

	public virtual void Setup(ICardBase cardBaseData = null, bool isCollection = false, bool isUnitTypeState = false) { }

}

