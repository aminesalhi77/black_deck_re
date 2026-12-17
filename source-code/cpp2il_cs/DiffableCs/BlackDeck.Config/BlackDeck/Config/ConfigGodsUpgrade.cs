namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGodsUpgrade", menuName = "ScriptableObject/Configs/ConfigGodsUpgrade", order = 0)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigGodsUpgrade : BaseConfig, IConfigGodsUpgrade, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <GetAbilityRanks>d__13 : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private int <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		[Nullable(0)]
		public ConfigGodsUpgrade <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private string cardName; //Field offset: 0x28
		[Nullable(0)]
		public string <>3__cardName; //Field offset: 0x30
		private AbilitySlot slot; //Field offset: 0x38
		public AbilitySlot <>3__slot; //Field offset: 0x3C
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private RankData[] <rankData>5__2; //Field offset: 0x40
		private int <level>5__3; //Field offset: 0x48
		private int <i>5__4; //Field offset: 0x4C

		private override int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetAbilityRanks>d__13(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Int32> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		[DebuggerHidden]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private List<RankData> strengthByRank; //Field offset: 0x18
	[SerializeField]
	private List<ConfigGodsUpgradeLevel> levels; //Field offset: 0x20
	[SerializeField]
	private List<InfoData> infos; //Field offset: 0x28
	private Dictionary<String, RankData[]> _godsLevelsConfig; //Field offset: 0x30

	private Dictionary<String, RankData[]> GodsLevelsConfig
	{
		private get { } //Length: 64
	}

	public ConfigGodsUpgrade() { }

	private Dictionary<String, RankData[]> CreateGodsLevelsConfig() { }

	private Dictionary<String, RankData[]> get_GodsLevelsConfig() { }

	public override int GetAbilityLevel(string cardName, int rank, AbilitySlot slot) { }

	[IteratorStateMachine(typeof(<GetAbilityRanks>d__13))]
	public override IEnumerable<Int32> GetAbilityRanks(string cardName, AbilitySlot slot) { }

	public override float GetGlobalStrengthMultipl(int level) { }

	public override int GetLevelUpPrice(int level) { }

	public override int GetLevelUpReward(int level) { }

	public override int GetPromotePrice(int rank) { }

	public override int GetPromoteReward(int rank) { }

	public override int GetStrength(string cardName, int rank, int level) { }

	public override void UpdateConfig(bool strict) { }

}

