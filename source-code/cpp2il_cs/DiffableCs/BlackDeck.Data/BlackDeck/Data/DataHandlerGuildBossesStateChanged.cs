namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerGuildBossesStateChanged : DataHandlerBase<DataRequestGuildBossesStateChanged, DataResultGuildBossesStateChanged>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public IConfigGuildBoss guildBossConfig; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(ValueTuple<GuildBossType, Int32, Boolean, List`1<ValueTuple`2<GuildBossDifficulty, Boolean>>> b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_1
	{
		public GuildBossDifficulty difficulty; //Field offset: 0x10

		public <>c__DisplayClass0_1() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__1(ValueTuple<GuildBossDifficulty, Boolean> k) { }

	}


	public DataHandlerGuildBossesStateChanged() { }

	private void ConvertDamageToChest(DataModelGuildBossDifficulty modelGuildBossDifficulty, bool isKilled, IConfigGuildBossDifficulty configGuildBossDifficulty) { }

	protected virtual bool HandleRequest(DataRequestGuildBossesStateChanged request, IDataRequestContext context) { }

}

