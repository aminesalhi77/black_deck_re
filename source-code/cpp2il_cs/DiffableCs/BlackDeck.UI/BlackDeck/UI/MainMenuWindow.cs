namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MainMenuWindow : BaseWindow, ITopPanelWindow
{
	[NullableContext(0)]
	internal enum MainMenuTheme
	{
		Default = 0,
		Winter = 1,
	}

	[Header("Controller")]
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private ActivityRewardsButton activityRewardsBtn; //Field offset: 0x120
	[SerializeField]
	[Space]
	private MainMenuWindowAnim anim; //Field offset: 0x128
	[SerializeField]
	private MainMenuWindowButtons buttons; //Field offset: 0x130
	[SerializeField]
	private MainMenuOffersList offersList; //Field offset: 0x138
	[SerializeField]
	private MissionButtonPanel missionButtonPanel; //Field offset: 0x140
	[SerializeField]
	private TwoPageSwapScroll twoPageSwapScroll; //Field offset: 0x148
	[SerializeField]
	[Space]
	private RectTransform vignette; //Field offset: 0x150
	[SerializeField]
	private RectTransform windowRect; //Field offset: 0x158
	[Header("Theme")]
	[SerializeField]
	[Space]
	private List<Image> themeImages; //Field offset: 0x160
	[SerializeField]
	private GameObject snowParticle; //Field offset: 0x168
	[HideInInspector]
	[SerializeField]
	private MainMenuTheme activeTheme; //Field offset: 0x170
	private IFeatureMainMenu _featureMainMenu; //Field offset: 0x178
	private IFeatureApplication _featureApplication; //Field offset: 0x180
	private IFeatureTutorial _featureTutorial; //Field offset: 0x188

	public MainMenuTheme ActiveTheme
	{
		 get { } //Length: 8
	}

	public MainMenuWindowAnim Anim
	{
		 get { } //Length: 8
	}

	public MainMenuWindowButtons Buttons
	{
		 get { } //Length: 8
	}

	public GameObject SnowParticle
	{
		 get { } //Length: 8
	}

	public List<Image> ThemeImages
	{
		 get { } //Length: 8
	}

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public MainMenuWindow() { }

	protected virtual void AfterOpen() { }

	public MainMenuTheme get_ActiveTheme() { }

	public MainMenuWindowAnim get_Anim() { }

	public MainMenuWindowButtons get_Buttons() { }

	public GameObject get_SnowParticle() { }

	public List<Image> get_ThemeImages() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void OnAfterCloseWindow(IBaseWindow baseWindow) { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnOpenWindow(IBaseWindow baseWindow) { }

	private void OnPageChangedHandler(int page) { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	public void SetAdventure() { }

	private void Update() { }

	private void UpdateTwoPageSwapScrollActive() { }

}

