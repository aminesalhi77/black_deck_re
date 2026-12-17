namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MapStageController : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__20_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(2)]
		internal IBaseWindow <SetupDungeons>b__20_2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public int index; //Field offset: 0x10
		[Nullable(0)]
		public IConfigDungeonChapter dungeonChapter; //Field offset: 0x18
		[Nullable(0)]
		public MapStageController <>4__this; //Field offset: 0x20

		public <>c__DisplayClass20_0() { }

		internal void <SetupDungeons>b__0() { }

		internal void <SetupDungeons>b__1() { }

	}

	private const string Localization = "Windows.Map."; //Field offset: 0x0
	[SerializeField]
	private DownloadImage backgroundDungeonsImage; //Field offset: 0x30
	[SerializeField]
	private MapDotDynamicGrid mapDotDynamicGrid; //Field offset: 0x38
	[SerializeField]
	private MapDotStageDynamicGrid mapDotStageDynamicGrid; //Field offset: 0x40
	[SerializeField]
	private MapPartDynamicGrid mapPartDynamicGrid; //Field offset: 0x48
	[SerializeField]
	[Space]
	private Transform levelsRoot; //Field offset: 0x50
	[SerializeField]
	[Space]
	private ScrollRect scrollMap; //Field offset: 0x58
	[SerializeField]
	private ScrollArrows scrollArrows; //Field offset: 0x60
	[SerializeField]
	[Space]
	private TowerMenuButton towerButton; //Field offset: 0x68
	[SerializeField]
	[Space]
	private SpriteAnimation towerPossibleLoot; //Field offset: 0x70
	[SerializeField]
	[Space]
	private DungeonFactionsButton dungeonFactionsButton; //Field offset: 0x78
	private readonly List<MapDotStageUI> _stages; //Field offset: 0x80
	private IFeatureDungeons _featureDungeons; //Field offset: 0x88
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x90
	private IFeatureCampaign _featureCampaign; //Field offset: 0x98

	public Vector2 MapPosition
	{
		 get { } //Length: 28
	}

	public MapStageController() { }

	private void ClearStage() { }

	public Vector2 get_MapPosition() { }

	public virtual void OnCreate() { }

	public void PlayOpenFX(int index, Action onComplete) { }

	public virtual void ResetElement() { }

	public void ScrollCampaingMap(Vector2 position) { }

	public void ScrollDungeonMapToCenter(Vector2 position) { }

	public void ScrollToCenterAnimation(Vector2 position, float time, Action onComplete = null) { }

	public void SetupCampaign(Nullable<Vector2> mapPosition) { }

	public void SetupDungeons(Nullable<Vector2> mapPosition) { }

	public void UpdateCampaign() { }

	public void UpdateDungeons() { }

}

