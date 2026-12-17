namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestGuildBossesStateChanged : BaseRequest<DataRequestGuildBossesStateChanged, DataResultGuildBossesStateChanged>
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 0})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"type", "revision", "isActive", "kills", null, null})]
	public IReadOnlyList<ValueTuple`4<GuildBossType, Int32, Boolean, List`1<ValueTuple`2<GuildBossDifficulty, Boolean>>>> BossesState; //Field offset: 0x48

	[JsonConstructor]
	public DataRequestGuildBossesStateChanged() { }

	public DataRequestGuildBossesStateChanged(IReadOnlyList<ValueTuple`4<GuildBossType, Int32, Boolean, List`1<ValueTuple`2<GuildBossDifficulty, Boolean>>>> bossesState) { }

}

