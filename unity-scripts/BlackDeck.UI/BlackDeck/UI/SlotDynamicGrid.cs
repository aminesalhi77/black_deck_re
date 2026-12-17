namespace BlackDeck.UI;

public class SlotDynamicGrid : DynamicGrid<SetItemSlot, IDataModelEquipment>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<SetItemSlot, IDataModelEquipment> CreateDynamicElement()
	{
		return null;
	}
}
