namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TownHallWindow : BaseWindow, ITopPanelWindow
{
	[NullableContext(0)]
	private enum TownHallPanelType
	{
		None = 0,
		Factions = 1,
		CardClasses = 2,
		CardLevel = 3,
	}

	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	[Space]
	private SwapStateButton factionsTabButton; //Field offset: 0x120
	[SerializeField]
	private SwapStateButton cardClassesTabButton; //Field offset: 0x128
	[SerializeField]
	private SwapStateButton cardLevelTabButton; //Field offset: 0x130
	[SerializeField]
	[Space]
	private GameObject factionsBackground; //Field offset: 0x138
	[SerializeField]
	private GameObject cardClassesBackground; //Field offset: 0x140
	[SerializeField]
	private GameObject cardLevelBackground; //Field offset: 0x148
	[SerializeField]
	[Space]
	private TownHallFactionsPanel factionsPanel; //Field offset: 0x150
	[SerializeField]
	private TownHallCardClassesPanel cardClassesPanel; //Field offset: 0x158
	[SerializeField]
	private TownHallCardLevelPanel cardLevelPanel; //Field offset: 0x160
	[SerializeField]
	[Space]
	private GameObject cardClassesLockTabTextState; //Field offset: 0x168
	[SerializeField]
	private GameObject cardClassesUnLockTabTextState; //Field offset: 0x170
	[SerializeField]
	private GameObject cardLevelLockTabTextState; //Field offset: 0x178
	[SerializeField]
	private GameObject cardLevelUnLockTabTextState; //Field offset: 0x180
	[SerializeField]
	[Space]
	private TMP_Text cardClassesLockTabText; //Field offset: 0x188
	[SerializeField]
	private TMP_Text cardLevelLockTabText; //Field offset: 0x190
	private TownHallPanelType _currentPanelType; //Field offset: 0x198
	private IFeatureCardLevelCap _featureCardLevelCap; //Field offset: 0x1A0
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1A8
	private IFeatureRank _featureRank; //Field offset: 0x1B0

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public TownHallWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public void OnCardClassesTabTap() { }

	public void OnCardLevelTabTap() { }

	public virtual void OnCreate() { }

	public void OnFactionsTabTap() { }

	public void OnInfoTap() { }

	protected virtual void OnOpen() { }

	private void RefreshTabState() { }

	private void ResetPanels() { }

	protected virtual void ResetWindow() { }

}

