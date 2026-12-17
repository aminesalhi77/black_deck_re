namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class RequestFragmentsButton : BaseElement
{
	[SerializeField]
	[Space]
	private GameObject commonState; //Field offset: 0x30
	[SerializeField]
	private GameObject noActiveRequestPanel; //Field offset: 0x38
	[SerializeField]
	private GameObject activeRequestPanel; //Field offset: 0x40
	[SerializeField]
	private TMP_Text commonStateButtonText; //Field offset: 0x48
	[SerializeField]
	[Space]
	private GameObject legendarySundayState; //Field offset: 0x50
	[SerializeField]
	private GameObject legendarySundayNoRequestState; //Field offset: 0x58
	[SerializeField]
	private ScaleAnim legendarySundayIconGlowAnimation; //Field offset: 0x60
	[SerializeField]
	[Space]
	private TimerBarUI timerBar; //Field offset: 0x68
	[SerializeField]
	[Space]
	private GameObject alertState; //Field offset: 0x70
	private IFeatureTimer _featureTimer; //Field offset: 0x78
	private IFeatureGuilds _featureGuilds; //Field offset: 0x80
	private IFeatureRank _featureRank; //Field offset: 0x88
	private readonly string _localizeWindowsKey; //Field offset: 0x90
	private readonly string _localizeInfoKey; //Field offset: 0x98

	public RequestFragmentsButton() { }

	private void DataEventGuildFragmentsHelpChangedHandler(IEventBase eventBase) { }

	private void DataEventGuildLegendarySundayChangedHandler(IEventBase eventBase) { }

	public void OnRequestFragmentsTap() { }

	private void OnTimerUpdated() { }

	private void OnUserRoleChanged(bool isPromoted) { }

	public virtual void ResetElement() { }

	public void Setup() { }

	private void UpdateAlert() { }

	private void UpdateButton() { }

	private void UpdateTimerBar(bool isCooldown) { }

}

