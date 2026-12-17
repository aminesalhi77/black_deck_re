namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarInfoTrophiesPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigGuildWarReward, Int32> <>9__24_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataLootConfig, Boolean> <>9__25_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetGuildCoinsAmount>b__25_0(IDataLootConfig l) { }

		[NullableContext(0)]
		internal int <SetupWeeklyPanel>b__24_0(IConfigGuildWarReward c) { }

	}

	private const string TrophiesTabLocKey = "PopUps.Guilds.GuildWar.InfoPopUp.TrophiesTab."; //Field offset: 0x0
	private const string AmountFormat = "<sprite name=GuildCoin> x{0}"; //Field offset: 0x0
	[SerializeField]
	private DownloadImage bronzeIcon; //Field offset: 0x30
	[SerializeField]
	private DownloadImage silverIcon; //Field offset: 0x38
	[SerializeField]
	private DownloadImage goldIcon; //Field offset: 0x40
	[SerializeField]
	private DownloadImage crystalIcon; //Field offset: 0x48
	[SerializeField]
	private TMP_Text desctiptionText; //Field offset: 0x50
	[SerializeField]
	[Space]
	private TabsPanel tabsPanel; //Field offset: 0x58
	[SerializeField]
	[Space]
	private TMP_Text dailyChampionWinAmountText; //Field offset: 0x60
	[SerializeField]
	private TMP_Text dailyRegularWinAmountText; //Field offset: 0x68
	[SerializeField]
	private TMP_Text dailyChampionDrawAmountText; //Field offset: 0x70
	[SerializeField]
	private TMP_Text dailyRegularDrawAmountText; //Field offset: 0x78
	[SerializeField]
	private TMP_Text dailyChampionLoseAmountText; //Field offset: 0x80
	[SerializeField]
	private TMP_Text dailyRegularLoseAmountText; //Field offset: 0x88
	[SerializeField]
	[Space]
	private RectTransform weeklyRuleItemsContent; //Field offset: 0x90
	[SerializeField]
	[Space]
	private TMP_Text[] mvpAttackAmountTexts; //Field offset: 0x98
	[SerializeField]
	private TMP_Text[] mvpDefendsAmountTexts; //Field offset: 0xA0
	private readonly List<GuildWarTrophiesWeeklyRuleItem> _weeklyRuleItems; //Field offset: 0xA8

	public GuildWarInfoTrophiesPanel() { }

	private int GetGuildCoinsAmount(IReadOnlyList<IDataLootConfig> loot) { }

	public virtual void OnCreate() { }

	private void OnTabSelected(TabInfo tabInfo) { }

	public virtual void ResetElement() { }

	private void SetDailyRewardText(GuildWarLeague league, GuildWarReward rewardType, TMP_Text dailyRewardText) { }

	private void SetMvpReward(IReadOnlyList<IConfigGuildWarReward> mvpRewards, TMP_Text[] mvpAmountTexts) { }

	public void Setup(GuildWarLeague league) { }

	private void SetupDailyPanel(GuildWarLeague league) { }

	private void SetupMvpPanel(GuildWarLeague league) { }

	private void SetupWeeklyPanel(GuildWarLeague league) { }

}

