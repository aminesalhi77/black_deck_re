namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(CanvasGroup))]
public class MoneyBoxWidget : MonoBehaviour, IWidget
{
	[SerializeField]
	private bool displayWhenOfferActive; //Field offset: 0x20
	[SerializeField]
	private TMP_Text label; //Field offset: 0x28
	private RectTransform _rectTransform; //Field offset: 0x30
	private IEventTime _eventTime; //Field offset: 0x38
	private IFeatureOffers _featureOffers; //Field offset: 0x40
	private IFeatureMoneyBox _moneyBox; //Field offset: 0x48
	private IFeatureTimer _featureTimer; //Field offset: 0x50
	public Action OnHide; //Field offset: 0x58
	public Action OnShow; //Field offset: 0x60

	public override RectTransform RectTransform
	{
		 get { } //Length: 168
	}

	public override bool Visible
	{
		 get { } //Length: 32
	}

	public MoneyBoxWidget() { }

	public override RectTransform get_RectTransform() { }

	public override bool get_Visible() { }

	public override void Hide() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnOffersChangedHandler() { }

	public void OnTap() { }

	public override void Show() { }

	private void UpdateTimer() { }

}

