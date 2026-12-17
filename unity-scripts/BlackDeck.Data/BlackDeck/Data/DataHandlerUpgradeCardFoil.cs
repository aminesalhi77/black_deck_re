namespace BlackDeck.Data;

internal sealed class DataHandlerUpgradeCardFoil : DataHandlerBase<DataRequestUpgradeCardFoil, DataResultUpgradeCardFoil>
{
	protected override bool HandleRequest(DataRequestUpgradeCardFoil request, IDataRequestContext context)
	{
		return false;
	}
}
