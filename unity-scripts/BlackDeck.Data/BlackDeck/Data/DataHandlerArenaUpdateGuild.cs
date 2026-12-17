namespace BlackDeck.Data;

internal sealed class DataHandlerArenaUpdateGuild : DataHandlerBase<DataRequestArenaUpdateGuild, DataResultArenaUpdateGuild>
{
	protected override bool HandleRequest(DataRequestArenaUpdateGuild request, IDataRequestContext context)
	{
		return false;
	}
}
