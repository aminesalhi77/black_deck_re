namespace BlackDeck.Data;

internal class DataHandlerSetDontShowSacrificeCardWithEquipments : DataHandlerBase<DataRequestSetDontShowSacrificeCardWithEquipments, DataResultSetDontShowSacrificeCardWithEquipments>
{
	protected override bool HandleRequest(DataRequestSetDontShowSacrificeCardWithEquipments request, IDataRequestContext context)
	{
		return false;
	}
}
