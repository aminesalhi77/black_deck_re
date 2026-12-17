namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DungeonHubPanel : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__23_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(2)]
		internal IBaseWindow <OnTap>b__23_0() { }

	}

	[SerializeField]
	private DownloadImage bgImage; //Field offset: 0x50
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x58
	[SerializeField]
	private DownloadImage energyIcon; //Field offset: 0x60
	[SerializeField]
	private TMP_Text energyText; //Field offset: 0x68
	[SerializeField]
	private GameObject energyState; //Field offset: 0x70
	[SerializeField]
	private GameObject disabledState; //Field offset: 0x78
	[SerializeField]
	private GameObject alertState; //Field offset: 0x80
	[SerializeField]
	private AlertPanel alertPanel; //Field offset: 0x88
	[SerializeField]
	private RectTransform lockIconRect; //Field offset: 0x90
	[SerializeField]
	private TimerBarUI timer; //Field offset: 0x98
	[SerializeField]
	private TimerBarUI timerDisabled; //Field offset: 0xA0
	[SerializeField]
	private TutorialDungeonHubPanelItem tutorialItem; //Field offset: 0xA8
	private ILocalization _localization; //Field offset: 0xB0
	private IFeatureDungeons _featureDungeons; //Field offset: 0xB8
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0xC0
	private IFeatureTimer _featureTimer; //Field offset: 0xC8
	private IFeatureResources _featureResources; //Field offset: 0xD0
	private IConfigDungeonChapter _dungeonChapter; //Field offset: 0xD8
	private bool _isAll; //Field offset: 0xE0
	private bool _isTimerState; //Field offset: 0xE1

	public DungeonHubPanel() { }

	public virtual void OnCreate() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigDungeonChapter dungeonChapter, bool isAll) { }

	private void UpdateInfo() { }

}

