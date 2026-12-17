namespace BlackDeck.Data;

internal sealed class DataHandlerDisableNewAvatarAlert : DataHandlerBase<DataRequestDisableNewAvatarAlert, DataResultDisableNewAvatarAlert>
{
	protected override bool HandleRequest(DataRequestDisableNewAvatarAlert request, IDataRequestContext context)
	{
		return false;
	}
}
