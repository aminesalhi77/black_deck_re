namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsStatsInfoPopUp : InfoPopUp
{
	[SerializeField]
	private GodsStatPanel strengthStatPanel; //Field offset: 0x1B8
	[SerializeField]
	private GodsStatPanel criticalDamageStatPanel; //Field offset: 0x1C0
	[SerializeField]
	private GodsStatPanel criticalChanceStatPanel; //Field offset: 0x1C8
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x1D0
	private IDeckCard _deckCard; //Field offset: 0x1D8

	public GodsStatsInfoPopUp() { }

	private void OnCardDestroyed(string id) { }

	public virtual void OnCreate() { }

	protected virtual void ResetWindow() { }

	public void Setup(IDeckCard deckCard, RectTransform rect) { }

}

