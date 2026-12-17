namespace BlackDeck.Data;

internal class DataHandlerTempleRaidingDestroyCell : DataHandlerBase<DataRequestTempleRaidingDestroyCell, DataResultTempleRaidingDestroyCell>
{
	protected override bool HandleRequest(DataRequestTempleRaidingDestroyCell request, IDataRequestContext context)
	{
		return false;
	}

	private void SendEvent(IDataEventTempleRaiding.EventType type, IDataEventTempleRaiding.TileContent content, DataRequestTempleRaidingDestroyCell request, IDataModelTempleRaiding data, IConfigTempleRaiding templeConfig)
	{
	}

	private void GenerateRandomLoot(DataRequestTempleRaidingDestroyCell request, IDataRequestContext context, IConfigTempleRaiding templeConfig, IGameRandom random, IGameTime time, SourceData source)
	{
	}
}
