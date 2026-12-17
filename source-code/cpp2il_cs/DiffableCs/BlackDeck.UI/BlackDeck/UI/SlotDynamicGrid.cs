namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class SlotDynamicGrid : DynamicGrid<SetItemSlot, IDataModelEquipment>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public SlotDynamicGrid() { }

	protected virtual DynamicElement<SetItemSlot, IDataModelEquipment> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

