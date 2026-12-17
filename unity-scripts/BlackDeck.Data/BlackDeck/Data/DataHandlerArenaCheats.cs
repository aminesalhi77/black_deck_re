namespace BlackDeck.Data;

internal sealed class DataHandlerArenaCheats : DataHandlerBase<DataRequestArenaCheats, DataResultArenaCheats>
{
	protected override bool HandleRequest(DataRequestArenaCheats request, IDataRequestContext context)
	{
		return false;
	}
}
