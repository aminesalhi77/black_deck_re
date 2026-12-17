namespace BlackDeck.Data;

internal sealed class DataHandlerSelectCardSkin : DataHandlerBase<DataRequestSelectCardSkin, DataRequestSelectCardSkinResult>
{
	protected override bool HandleRequest(DataRequestSelectCardSkin request, IDataRequestContext context)
	{
		return false;
	}

	private bool SelectDefaultSkin(DataRequestSelectCardSkin request, IDataRequestContext context)
	{
		return false;
	}

	private bool SelectSkin(DataRequestSelectCardSkin request, IDataRequestContext context)
	{
		return false;
	}

	private string UnSelectSkin(DataRequestSelectCardSkin request, IDataRequestContext context)
	{
		return null;
	}
}
