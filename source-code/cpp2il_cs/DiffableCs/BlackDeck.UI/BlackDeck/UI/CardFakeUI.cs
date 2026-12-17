namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardFakeUI : CardBaseUI
{
	[SerializeField]
	[Space]
	private PanelCardRarity panelCardRarity; //Field offset: 0x90
	[SerializeField]
	[Space]
	private StarsPanel stars; //Field offset: 0x98
	[SerializeField]
	[Space]
	private GameObject newLabel; //Field offset: 0xA0
	private bool _cardRarityNotNull; //Field offset: 0xA8
	private IFeatureTimer _featureTimer; //Field offset: 0xB0

	public PanelCardRarity PanelCardRarity
	{
		 get { } //Length: 8
	}

	public StarsPanel Stars
	{
		 get { } //Length: 8
	}

	public CardFakeUI() { }

	public PanelCardRarity get_PanelCardRarity() { }

	public StarsPanel get_Stars() { }

	public virtual void OnCreate() { }

	protected virtual bool RarityFrameVisible() { }

	public virtual void ResetElement() { }

	public void Setup(string cardImageID = null) { }

	public void Setup(IConfigCard config) { }

}

