namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerGuildWarGodStartBattle : DataHandlerBase<DataRequestGuildWarGodStartBattle, DataResultGuildWarGodStartBattle>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, ObscuredString> <>9__0_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal ObscuredString <HandleRequest>b__0_1(string c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DataPlayer player; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(string cardId) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__2(string cardId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_1
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass0_1() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__3(DataModelCard c) { }

	}


	public DataHandlerGuildWarGodStartBattle() { }

	protected virtual bool HandleRequest(DataRequestGuildWarGodStartBattle request, IDataRequestContext context) { }

}

