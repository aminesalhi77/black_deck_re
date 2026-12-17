namespace BlackDeck.Data;

internal sealed class DataHandlerUpgradeCardLevelCap : DataHandlerBase<DataRequestUpgradeCardLevelCap, DataResultUpgradeCardLevelCap>
{
	protected override bool HandleRequest(DataRequestUpgradeCardLevelCap request, IDataRequestContext context)
	{
		return false;
	}
}
