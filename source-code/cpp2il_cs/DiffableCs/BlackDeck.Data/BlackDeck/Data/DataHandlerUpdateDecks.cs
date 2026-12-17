namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerUpdateDecks : DataHandlerBase<DataRequestUpdateDecks, DataResultUpdateDecks>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelCard, Boolean> <>9__0_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<DataModelCard, Boolean> <>9__0_2; //Field offset: 0x10
		[Nullable(0)]
		public static Func<DataModelCard, String> <>9__0_3; //Field offset: 0x18
		[Nullable(0)]
		public static Func<DataModelCard, String> <>9__0_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<DataModelCard, Boolean> <>9__0_5; //Field offset: 0x28
		[Nullable(0)]
		public static Func<DataModelCard, Boolean> <>9__0_6; //Field offset: 0x30
		[Nullable(0)]
		public static Func<DataModelCard, String> <>9__0_7; //Field offset: 0x38
		[Nullable(0)]
		public static Func<DataModelCard, String> <>9__0_4; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <HandleRequest>b__0_0(DataModelCard c) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_1(DataModelCard c) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_2(DataModelCard c) { }

		[NullableContext(0)]
		internal string <HandleRequest>b__0_3(DataModelCard c) { }

		[NullableContext(0)]
		internal string <HandleRequest>b__0_4(DataModelCard c) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_5(DataModelCard c) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_6(DataModelCard c) { }

		[NullableContext(0)]
		internal string <HandleRequest>b__0_7(DataModelCard c) { }

	}


	public DataHandlerUpdateDecks() { }

	protected virtual bool HandleRequest(DataRequestUpdateDecks requestUpdateDecks, IDataRequestContext context) { }

}

