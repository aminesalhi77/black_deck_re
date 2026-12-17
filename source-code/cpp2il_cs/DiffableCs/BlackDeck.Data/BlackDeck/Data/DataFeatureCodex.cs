namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureCodex : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DataFeatureCodex <>4__this; //Field offset: 0x10
		public FractionType fraction; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <GetFoundCardsCount>b__0(ObscuredString cardId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(0)]
		public DataFeatureCodex <>4__this; //Field offset: 0x10
		public FractionType fraction; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		[NullableContext(0)]
		internal bool <GetNewCardsCount>b__0(ObscuredString cardId) { }

	}


	public DataFeatureCodex() { }

	public IReadOnlyList<IDataModelItem> GetCardReward(string cardId) { }

	public int GetFoundCardsCount(FractionType fraction = 0) { }

	public int GetNewCardsCount(FractionType fraction = 0) { }

	public bool IsCardFound(string cardId) { }

}

