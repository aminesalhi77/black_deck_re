namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestGuildWarChanged : BaseRequest<DataRequestGuildWarChanged, DataResultGuildWarChanged>
{
	public string CurrentWarId; //Field offset: 0x48
	public long WarEnergyRefreshTimeTicks; //Field offset: 0x50

	[JsonConstructor]
	public DataRequestGuildWarChanged() { }

	public DataRequestGuildWarChanged(string currentWarId, long warEnergyRefreshTimeTicks) { }

}

