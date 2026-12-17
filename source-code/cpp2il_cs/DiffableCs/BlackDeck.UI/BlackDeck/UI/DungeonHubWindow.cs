namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DungeonHubWindow : BaseWindow, ITopPanelWindow
{
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private RectTransform root; //Field offset: 0x120
	[SerializeField]
	private RectTransform startComingNextPosition; //Field offset: 0x128
	[SerializeField]
	private RectTransform comingNextLabel; //Field offset: 0x130
	[SerializeField]
	private DungeonHubPanel dungeonAllPanel; //Field offset: 0x138
	private readonly List<DungeonHubPanel> _panels; //Field offset: 0x140
	private IAssets _assets; //Field offset: 0x148
	private IFeatureDungeons _featureDungeons; //Field offset: 0x150
	private IFeatureTimer _featureTimer; //Field offset: 0x158
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x160
	private IFeatureTutorial _featureTutorial; //Field offset: 0x168
	private List<IConfigDungeonChapter> _chaptersSorted; //Field offset: 0x170
	private int _startComingNextPosition; //Field offset: 0x178

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public DungeonHubWindow() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnTimerUpdated>b__21_0(IConfigDungeonChapter c) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnTimerUpdated>b__21_1(IConfigDungeonChapter c) { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdated() { }

	protected virtual void ResetWindow() { }

	public void ShowInfoOnClick() { }

	private void UpdateDungeons(List<IConfigDungeonChapter> chaptersSorted) { }

}

