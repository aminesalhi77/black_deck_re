namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArenaLeagueInfo : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__15_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelItem, Int32> <>9__15_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__15_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelItem, Int32> <>9__15_3; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__15_4; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IDataModelItem, Int32> <>9__15_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SetupMedalBonus>b__15_0(IDataModelItem i) { }

		[NullableContext(0)]
		internal int <SetupMedalBonus>b__15_1(IDataModelItem i) { }

		[NullableContext(0)]
		internal bool <SetupMedalBonus>b__15_2(IDataModelItem i) { }

		[NullableContext(0)]
		internal int <SetupMedalBonus>b__15_3(IDataModelItem i) { }

		[NullableContext(0)]
		internal bool <SetupMedalBonus>b__15_4(IDataModelItem i) { }

		[NullableContext(0)]
		internal int <SetupMedalBonus>b__15_5(IDataModelItem i) { }

	}

	[SerializeField]
	private TMP_Text deckStrengthBonus; //Field offset: 0x30
	[SerializeField]
	private TMP_Text medalBonus; //Field offset: 0x38
	[SerializeField]
	private DownloadImage medalBonusIcon; //Field offset: 0x40
	[SerializeField]
	[Space]
	private RectTransform deckStrengthBonusPos; //Field offset: 0x48
	[SerializeField]
	private RectTransform medalBonusPos; //Field offset: 0x50
	[SerializeField]
	[Space]
	private Transform rewardsRoot; //Field offset: 0x58
	[SerializeField]
	[Space]
	private ArenaLeagueRewardElement leagueReward; //Field offset: 0x60
	private IFeatureArena _featureArena; //Field offset: 0x68
	private ResourceType _medalResType; //Field offset: 0x70
	private readonly List<GameItem> _gameItems; //Field offset: 0x78

	public ArenaLeagueInfo() { }

	public virtual void OnCreate() { }

	public void OnMedalBonusInfoClick() { }

	public void OnStrengthBonusInfoClick() { }

	public virtual void ResetElement() { }

	internal void Setup(IConfigArenaLeague leagueCfg) { }

	private void SetupMedalBonus(IConfigArenaLeague leagueCfg) { }

	private void SetupRewards(IConfigArenaLeague leagueCfg) { }

}

