namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGodsSummon", menuName = "ScriptableObject/ConfigGodsSummon")]
[Nullable(0)]
[NullableContext(1)]
public class ConfigGodsSummon : BaseConfig, IConfigGodsSummon, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigGodsSummonWeight, Int32> <>9__13_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IConfigGodsSummonWeight, Int32> <>9__14_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <GetRandomAmountFromItem>b__13_0(IConfigGodsSummonWeight w) { }

		[NullableContext(0)]
		internal int <GetWeightsRate>b__14_0(IConfigGodsSummonWeight w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<String> topPowerIds; //Field offset: 0x10
		[Nullable(0)]
		public ConfigGodsSummon <>4__this; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		[NullableContext(0)]
		internal float <GetRandomItem>b__0(IConfigGodsSummonItem item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_1
	{
		[Nullable(0)]
		public IConfigGodsSummonItem item; //Field offset: 0x10

		public <>c__DisplayClass12_1() { }

		[NullableContext(0)]
		internal bool <GetRandomItem>b__1(string i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_2
	{
		[Nullable(0)]
		public IConfigGodsSummonItem item; //Field offset: 0x10

		public <>c__DisplayClass12_2() { }

		[NullableContext(0)]
		internal bool <GetRandomItem>b__2(string i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public float totalWeights; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		[NullableContext(0)]
		internal ValueTuple<Int32, Single> <GetWeightsRate>b__1(IConfigGodsSummonWeight w) { }

	}

	[SerializeField]
	private ConfigGodsSummonMain main; //Field offset: 0x18
	[SerializeField]
	private List<ConfigGodsSummonDropType> dropTypes; //Field offset: 0x20
	[SerializeField]
	private List<ConfigGodsSummonItem> existItems; //Field offset: 0x28
	[SerializeField]
	private List<ConfigGodsSummonItem> notExistItems; //Field offset: 0x30

	public override IReadOnlyList<IConfigGodsSummonDropType> DropTypes
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigGodsSummonItem> ExistItems
	{
		 get { } //Length: 8
	}

	public override IConfigGodsSummonMain Main
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigGodsSummonItem> NotExistItems
	{
		 get { } //Length: 8
	}

	public ConfigGodsSummon() { }

	public override IReadOnlyList<IConfigGodsSummonDropType> get_DropTypes() { }

	public override IReadOnlyList<IConfigGodsSummonItem> get_ExistItems() { }

	public override IConfigGodsSummonMain get_Main() { }

	public override IReadOnlyList<IConfigGodsSummonItem> get_NotExistItems() { }

	public override int GetRandomAmountFromItem(IConfigGodsSummonItem item, IGameRandom random) { }

	public override IConfigGodsSummonItem GetRandomItem(IReadOnlyList<IConfigGodsSummonItem> items, IReadOnlyList<String> topPowerIds, IGameRandom random) { }

	public override IReadOnlyList<ValueTuple`2<Int32, Single>> GetWeightsRate(IReadOnlyList<IConfigGodsSummonWeight> weights) { }

	public override void UpdateConfig(bool strict) { }

}

