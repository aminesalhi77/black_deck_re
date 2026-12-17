namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerGuildLeave : DataHandlerBase<DataRequestGuildLeave, DataResultGuildLeave>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<GuildBossType, DataModelGuildBoss>, IEnumerable`1<KeyValuePair`2<GuildBossDifficulty, DataModelGuildBossDifficulty>>> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IEnumerable<KeyValuePair`2<GuildBossDifficulty, DataModelGuildBossDifficulty>> <HandleRequest>b__0_0(KeyValuePair<GuildBossType, DataModelGuildBoss> bossPair) { }

	}


	public DataHandlerGuildLeave() { }

	protected virtual bool HandleRequest(DataRequestGuildLeave request, IDataRequestContext context) { }

}

