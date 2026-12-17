using System;

namespace BlackDeck;

public class EquipUnEquipSlotSparringPitRequest : BaseRequest<EquipUnEquipSlotSparringPitRequest, EquipUnEquipSlotSparringPitResult>
{
	public int SlotIndex;

	public DateTime TimeNow;

	public string EquipCardId;

	public string UnEquipCardId;
}
