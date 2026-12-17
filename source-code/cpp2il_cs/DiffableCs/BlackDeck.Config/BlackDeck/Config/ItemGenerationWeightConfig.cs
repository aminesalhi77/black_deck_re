namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ItemGenerationWeightConfig : IConfigItemGenerationWeight
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Weight, Boolean> <>9__16_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Weight, Int32> <>9__16_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetRandomValue>b__16_1(Weight weight) { }

		[NullableContext(0)]
		internal int <GetRandomValue>b__16_2(Weight x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> ignoreValue; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		[NullableContext(0)]
		internal bool <GetRandomValue>b__0(Weight weight) { }

	}

	[FormerlySerializedAs("_id")]
	[SerializeField]
	private string id; //Field offset: 0x10
	[FormerlySerializedAs("_type")]
	[SerializeField]
	private WeightItemType type; //Field offset: 0x18
	[FormerlySerializedAs("_filterType")]
	[SerializeField]
	private WeightFilterType filterType; //Field offset: 0x1C
	[FormerlySerializedAs("_filter")]
	[SerializeField]
	private string filter; //Field offset: 0x20
	[FormerlySerializedAs("_weights")]
	[SerializeField]
	private List<Weight> weights; //Field offset: 0x28

	public override string Filter
	{
		 get { } //Length: 8
	}

	public override WeightFilterType FilterType
	{
		 get { } //Length: 8
	}

	public override string Id
	{
		 get { } //Length: 8
	}

	public override WeightItemType Type
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IWeight> Weights
	{
		 get { } //Length: 8
	}

	public ItemGenerationWeightConfig(String[] value) { }

	public override string get_Filter() { }

	public override WeightFilterType get_FilterType() { }

	public override string get_Id() { }

	public override WeightItemType get_Type() { }

	public override IReadOnlyList<IWeight> get_Weights() { }

	public override string GetRandomValue(List<String> ignoreValue, IGameRandom random) { }

}

