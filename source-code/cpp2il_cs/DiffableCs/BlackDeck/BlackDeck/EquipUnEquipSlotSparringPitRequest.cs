namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class EquipUnEquipSlotSparringPitRequest : BaseRequest<EquipUnEquipSlotSparringPitRequest, EquipUnEquipSlotSparringPitResult>
{
	public int SlotIndex; //Field offset: 0x48
	public DateTime TimeNow; //Field offset: 0x50
	public string EquipCardId; //Field offset: 0x58
	public string UnEquipCardId; //Field offset: 0x60

	public EquipUnEquipSlotSparringPitRequest() { }

}

