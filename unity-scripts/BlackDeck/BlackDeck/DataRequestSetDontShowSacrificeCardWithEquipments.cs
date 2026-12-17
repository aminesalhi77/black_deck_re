namespace BlackDeck;

public class DataRequestSetDontShowSacrificeCardWithEquipments : BaseRequest<DataRequestSetDontShowSacrificeCardWithEquipments, DataResultSetDontShowSacrificeCardWithEquipments>
{
	public bool NewState;

	public DataRequestSetDontShowSacrificeCardWithEquipments(bool newState)
	{
	}
}
