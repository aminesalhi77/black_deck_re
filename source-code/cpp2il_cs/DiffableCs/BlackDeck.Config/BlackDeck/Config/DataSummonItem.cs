namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DataSummonItem : IDataSummonItem, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ISummonIndex, Single> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal float <get_WeightsSum>b__6_0(ISummonIndex x) { }

	}

	[NullableContext(0)]
	internal class SummonIndex : ISummonIndex, IComparable<SummonIndex>, ISerializationCallbackReceiver
	{
		[SerializeField]
		private float weight; //Field offset: 0x10
		[SerializeField]
		private int index; //Field offset: 0x14
		private ObscuredFloat _obscuredWeight; //Field offset: 0x18
		private ObscuredInt _obscuredIndex; //Field offset: 0x30

		[JsonProperty("index")]
		public override int Index
		{
			 get { } //Length: 48
		}

		[JsonProperty("weight")]
		public override float Weight
		{
			 get { } //Length: 48
		}

		public SummonIndex(float weight, int index) { }

		[NullableContext(1)]
		public override int CompareTo(SummonIndex other) { }

		public override int get_Index() { }

		public override float get_Weight() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

	}

	[SerializeField]
	private SummonRarityType rarity; //Field offset: 0x10
	[SerializeField]
	[Space]
	private float firstCycleMultiplier; //Field offset: 0x14
	[SerializeField]
	private List<SummonIndex> indexesWeights; //Field offset: 0x18
	[SerializeField]
	[Space]
	private List<String> cards; //Field offset: 0x20
	private ObscuredFloat _obscuredWeightsSum; //Field offset: 0x28
	private ObscuredInt _obscuredRarity; //Field offset: 0x40

	[JsonProperty("cards")]
	public override IReadOnlyList<String> Cards
	{
		 get { } //Length: 8
	}

	[JsonProperty("firstCycleMult")]
	public override float FirstCycleMultiplier
	{
		 get { } //Length: 8
	}

	[JsonProperty("indexWeights")]
	public override IReadOnlyList<ISummonIndex> IndexWeights
	{
		 get { } //Length: 8
	}

	[JsonProperty("rarity")]
	public override SummonRarityType Rarity
	{
		 get { } //Length: 48
	}

	[JsonProperty("weightsSum")]
	public override float WeightsSum
	{
		 get { } //Length: 376
	}

	public DataSummonItem() { }

	public DataSummonItem(SummonRarityType rarity, float firstCycleMultiplier, List<String> cards) { }

	public DataSummonItem(float firstCycleMultiplier, List<SummonIndex> indexesWeights, SummonRarityType rarity) { }

	public void AddIndexWeight(float weight, int index) { }

	public override IReadOnlyList<String> get_Cards() { }

	public override float get_FirstCycleMultiplier() { }

	public override IReadOnlyList<ISummonIndex> get_IndexWeights() { }

	public override SummonRarityType get_Rarity() { }

	public override float get_WeightsSum() { }

	public override float GetChance() { }

	public override int GetFirstCycleIndex(IGameRandom random) { }

	public override int GetRandomIndex(IGameRandom random) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void SortIndexesWeights() { }

}

