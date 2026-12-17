namespace BlackDeck.Data;

internal sealed class DataHandlerUpgradeCardSkin : DataHandlerBase<DataRequestUpgradeCardSkin, DataRequestUpgradeCardSkinResult>
{
	protected override bool HandleRequest(DataRequestUpgradeCardSkin request, IDataRequestContext context)
	{
		return false;
	}
}
