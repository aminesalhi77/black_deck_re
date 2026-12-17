namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerTempleRaidingReshuffle : DataHandlerBase<DataRequestTempleRaidingReshuffle, DataResultTempleRaidingReshuffle>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelTempleRaidingItem, Vector2Int> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal Vector2Int <HandleRequest>b__0_0(DataModelTempleRaidingItem x) { }

	}


	public DataHandlerTempleRaidingReshuffle() { }

	protected virtual bool HandleRequest(DataRequestTempleRaidingReshuffle request, IDataRequestContext context) { }

}

