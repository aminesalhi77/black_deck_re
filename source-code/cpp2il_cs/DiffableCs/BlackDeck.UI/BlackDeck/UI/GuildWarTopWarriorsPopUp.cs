namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildWarTopWarriorsPopUp : BaseWindowWithData<GuildWarTopWarriorsPopUpData>, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"userDP", "userDamage"})]
		public static Func<KeyValuePair`2<NetworkGuildWarChampion, ValueTuple`2<BigNumber, Int32>>, Int32> <>9__17_0; //Field offset: 0x8
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"userDP", "userDamage"})]
		public static Func<KeyValuePair`2<NetworkGuildWarChampion, ValueTuple`2<BigNumber, Int32>>, BigNumber> <>9__17_1; //Field offset: 0x10
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"userDP", "userDamage"})]
		public static Func<KeyValuePair`2<NetworkGuildWarChampion, ValueTuple`2<BigNumber, Int32>>, NetworkGuildWarChampion> <>9__17_2; //Field offset: 0x18
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"userDP", "userDamage", "userDP", "userDamage"})]
		public static Func<KeyValuePair`2<NetworkGuildWarChampion, ValueTuple`2<BigNumber, Int32>>, ValueTuple`2<BigNumber, Int32>> <>9__17_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <OpenTab>b__17_0(KeyValuePair<NetworkGuildWarChampion, ValueTuple`2<BigNumber, Int32>> pair) { }

		[NullableContext(0)]
		internal BigNumber <OpenTab>b__17_1(KeyValuePair<NetworkGuildWarChampion, ValueTuple`2<BigNumber, Int32>> pair) { }

		[NullableContext(0)]
		internal NetworkGuildWarChampion <OpenTab>b__17_2(KeyValuePair<NetworkGuildWarChampion, ValueTuple`2<BigNumber, Int32>> pair) { }

		[NullableContext(0)]
		internal ValueTuple<BigNumber, Int32> <OpenTab>b__17_3(KeyValuePair<NetworkGuildWarChampion, ValueTuple`2<BigNumber, Int32>> pair) { }

	}

	[SerializeField]
	[Space]
	private TabsPanel tabsPanel; //Field offset: 0x120
	[SerializeField]
	[Space]
	private EffectScroll scrollAttackers; //Field offset: 0x128
	[SerializeField]
	private EffectScroll scrollDefenders; //Field offset: 0x130
	[SerializeField]
	[Space]
	private GameObject emptyStateAttackers; //Field offset: 0x138
	[SerializeField]
	private GameObject emptyStateDefenders; //Field offset: 0x140
	private readonly List<GuildWarTopWarriorPlayerInfo> _topAttackers; //Field offset: 0x148
	private readonly List<GuildWarTopWarriorPlayerInfo> _topDefenders; //Field offset: 0x150
	private IFeatureGuilds _featureGuilds; //Field offset: 0x158
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x160
	private IDictionary<String, NetworkGuildWarChampion> _championsAttack; //Field offset: 0x168
	private IDictionary<String, NetworkGuildWarChampion> _championsDefend; //Field offset: 0x170

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarTopWarriorsPopUp() { }

	public virtual WindowType get_WindowType() { }

	private NetworkGuildWarChampion GetChampionAttack(string userId) { }

	private NetworkGuildWarChampion GetChampionDefend(string userId) { }

	public virtual void OnCreate() { }

	private void OnGuildWarsChanged() { }

	protected virtual void OnOpen() { }

	private void OnTabSelected(TabInfo tabInfo) { }

	private void OpenTab(Dictionary<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> users, ICollection<GuildWarTopWarriorPlayerInfo> playerInfos, EffectScroll scroll, GameObject emptyState, bool isAttack) { }

	private void ResetScrolls() { }

	protected virtual void ResetWindow() { }

}

