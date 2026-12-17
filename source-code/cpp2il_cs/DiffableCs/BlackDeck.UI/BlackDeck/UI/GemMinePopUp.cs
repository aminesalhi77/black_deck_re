namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GemMinePopUp : BaseWindow
{
	private const ResourceType ResType = 2; //Field offset: 0x0
	[SerializeField]
	private GameObject collectState; //Field offset: 0x118
	[SerializeField]
	private GameObject timerState; //Field offset: 0x120
	[SerializeField]
	private GameObject buttonState; //Field offset: 0x128
	[SerializeField]
	private GameObject maxState; //Field offset: 0x130
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x138
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x140
	[SerializeField]
	private TMP_Text speedText; //Field offset: 0x148
	[SerializeField]
	private TMP_Text capacityText; //Field offset: 0x150
	[SerializeField]
	private TMP_Text buttonText; //Field offset: 0x158
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x160
	private IFeatureGemMine _featureGemMine; //Field offset: 0x168
	private int _level; //Field offset: 0x170
	private int _capacity; //Field offset: 0x174
	private IFeatureTimer _featureTimer; //Field offset: 0x178

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GemMinePopUp() { }

	public virtual WindowType get_WindowType() { }

	public void OnCollectTap() { }

	protected virtual void OnOpen() { }

	public void OnUpgradeTap() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	private void TimerUpdated() { }

	private void UpdateInfo() { }

}

