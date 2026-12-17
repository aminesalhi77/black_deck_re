namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureCardSkins : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigCardSkinStatLevel, Int32> <>9__8_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <GetCardSkinConfig>b__8_1(IConfigCardSkinStatLevel sl) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public string skinId; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		[NullableContext(0)]
		internal bool <TryGetCardSkinConfig>b__0(IConfigCardSkin cardSkin) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public int skinLevel; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		[NullableContext(0)]
		internal bool <GetSkinStatLevelConfig>b__0(IConfigCardSkinStatLevel sl) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public int level; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		[NullableContext(0)]
		internal bool <GetCardSkinUpgradeLevelConfig>b__0(IConfigCardSkinUpgradeLevel l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public string skinId; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <GetCardSkinConfig>b__0(IConfigCardSkin cardSkin) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		[NullableContext(0)]
		internal bool <GetCardSkinsConfigs>b__0(IConfigCardSkin cardSkin) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public string skinId; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal bool <GetCardSkinConfig>b__0(IConfigCardSkin s) { }

	}

	private readonly Dictionary<String, IConfigCardSkin> _cardSkinsBySkinIdConfigsCache; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"skinId", "skinLevel"})]
	private readonly Dictionary<ValueTuple`2<String, Int32>, IConfigCardSkinStatLevel> _statLevelCache; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"cardId", "skinId", "level"})]
	private readonly Dictionary<ValueTuple`3<String, String, Int32>, IConfigCardSkinUpgradeLevel> _upgradeLevelCache; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"cardId", "skinId"})]
	private readonly Dictionary<ValueTuple`2<String, String>, IConfigCardSkin> _skinConfigCache; //Field offset: 0x38
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"cardId", "skinId"})]
	private readonly Dictionary<ValueTuple`2<String, String>, IConfigCardSkinStatLevel> _skinStatsMaxLevelCache; //Field offset: 0x40
	private readonly Dictionary<String, IReadOnlyList`1<IConfigCardSkin>> _cardSkinsByCardIdConfigsCache; //Field offset: 0x48

	public DataFeatureCardSkins() { }

	public IReadOnlyDictionary<AbilityStatsType, Single> GetAttachedSkinsStats(List<NetworkPlayerDeckCardSkin> cardSkins) { }

	public int GetAvatarSkinUnlockLevel() { }

	public IConfigCardSkin GetCardSkinConfig(string skinId) { }

	public IConfigCardSkin GetCardSkinConfig(string cardId, string skinId) { }

	public IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(string cardId) { }

	public IConfigCardSkinUpgradeLevel GetCardSkinUpgradeLevelConfig(string cardId, string skinId, int level) { }

	public int GetMaxSkinLevel(string cardId, string skinId) { }

	public IReadOnlyDictionary<ResourceType, Int32> GetSkinResetResources(string cardId, string skinId, int level) { }

	public IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int skinLevel) { }

	public bool IsCardSkinsLocked() { }

	public bool IsCardSupportSkins(IDeckCard card) { }

	public IConfigCardSkin TryGetCardSkinConfig(string skinId) { }

	private void UpdateCardSkinStat(Dictionary<AbilityStatsType, Single> stats, AbilityStatsType statType, float value) { }

}

