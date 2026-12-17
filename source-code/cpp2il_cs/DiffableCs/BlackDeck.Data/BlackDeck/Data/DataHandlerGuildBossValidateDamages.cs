namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerGuildBossValidateDamages : DataHandlerBase<DataRequestGuildBossValidateDamages, DataResultGuildBossValidateDamages>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public KeyValuePair<GuildBossType, DataModelGuildBoss> bossPair; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(NetworkGuildBossInfo b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_1
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public KeyValuePair<GuildBossDifficulty, DataModelGuildBossDifficulty> difficultyPair; //Field offset: 0x10

		public <>c__DisplayClass0_1() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__1(NetworkGuildBossDifficulty d) { }

	}


	public DataHandlerGuildBossValidateDamages() { }

	protected virtual bool HandleRequest(DataRequestGuildBossValidateDamages request, IDataRequestContext context) { }

}

