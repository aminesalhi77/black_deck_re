namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelIAP : DataRootModelBase, IDataModelIAP
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataPurchase, Int64> <>9__3_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<DataPurchase, Int64> <>9__5_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal long <ClearPurchaseLoot>b__5_1(DataPurchase p) { }

		[NullableContext(0)]
		internal long <GetLastPurchase>b__3_1(DataPurchase p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public string productId; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		[NullableContext(0)]
		internal bool <GetLastPurchase>b__0(DataPurchase p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public string productId; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		[NullableContext(0)]
		internal bool <ClearPurchaseLoot>b__0(DataPurchase p) { }

	}

	[JsonProperty("Purchases")]
	public List<DataPurchase> Purchases; //Field offset: 0x10

	[JsonIgnore]
	[ProtoMember(1, Name = "Purchases")]
	public List<DataPurchase> PurchasesProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelIAP() { }

	internal void ClearPurchaseLoot(string productId) { }

	public List<DataPurchase> get_PurchasesProto() { }

	public override IDataPurchase GetLastPurchase(string productId) { }

	public void set_PurchasesProto(List<DataPurchase> value) { }

}

