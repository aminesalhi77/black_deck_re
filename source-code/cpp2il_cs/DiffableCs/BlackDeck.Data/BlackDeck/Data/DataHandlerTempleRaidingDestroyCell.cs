namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerTempleRaidingDestroyCell : DataHandlerBase<DataRequestTempleRaidingDestroyCell, DataResultTempleRaidingDestroyCell>
{

	public DataHandlerTempleRaidingDestroyCell() { }

	private void GenerateRandomLoot(DataRequestTempleRaidingDestroyCell request, IDataRequestContext context, IConfigTempleRaiding templeConfig, IGameRandom random, IGameTime time, SourceData source) { }

	protected virtual bool HandleRequest(DataRequestTempleRaidingDestroyCell request, IDataRequestContext context) { }

	private void SendEvent(EventType type, TileContent content, DataRequestTempleRaidingDestroyCell request, IDataModelTempleRaiding data, IConfigTempleRaiding templeConfig) { }

}

