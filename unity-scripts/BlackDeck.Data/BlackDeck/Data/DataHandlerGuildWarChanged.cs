namespace BlackDeck.Data;

internal sealed class DataHandlerGuildWarChanged : DataHandlerBase<DataRequestGuildWarChanged, DataResultGuildWarChanged>
{
	protected override bool HandleRequest(DataRequestGuildWarChanged request, IDataRequestContext context)
	{
		return false;
	}
}
