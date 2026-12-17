namespace BlackDeck.Data;

internal class DataHandlerChangeAvatarIndex : DataHandlerBase<DataRequestChangeAvatarIndex, DataResultChangeAvatarIndex>
{
	protected override bool HandleRequest(DataRequestChangeAvatarIndex request, IDataRequestContext context)
	{
		return false;
	}
}
