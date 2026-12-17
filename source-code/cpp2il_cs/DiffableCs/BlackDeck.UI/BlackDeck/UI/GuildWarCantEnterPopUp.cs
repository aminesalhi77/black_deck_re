namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildWarCantEnterPopUp : BaseWindowWithData<GuildWarCantEnterPopUpData>, IGuildWindow
{
	[Header("Controller")]
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x120
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x128
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x130
	[SerializeField]
	private GameObject outOfAttemptsState; //Field offset: 0x138
	[SerializeField]
	private GameObject pickAnotherCardsState; //Field offset: 0x140
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x148
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x150
	private IFeatureTimer _featureTimer; //Field offset: 0x158
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x160

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarCantEnterPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdated() { }

	public virtual void ResetElement() { }

}

