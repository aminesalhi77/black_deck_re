namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class XPBoostEnableInfoPopUp : InfoPopUp
{
	[SerializeField]
	private TextMeshProUGUI _descriptionText; //Field offset: 0x1B8
	[SerializeField]
	private TextMeshProUGUI _timerText; //Field offset: 0x1C0
	[SerializeField]
	private TimerBarUI _timer; //Field offset: 0x1C8
	private IXPBoostFeature _xpBoostFeature; //Field offset: 0x1D0
	private IFeatureTimer _featureTimer; //Field offset: 0x1D8

	public XPBoostEnableInfoPopUp() { }

	public virtual void OnCreate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected virtual void OnOpen() { }

	private void StateChangedHandler(bool isActive) { }

	private void TimerUpdatedHandler() { }

}

