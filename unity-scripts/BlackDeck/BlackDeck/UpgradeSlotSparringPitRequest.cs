using System;

namespace BlackDeck;

public class UpgradeSlotSparringPitRequest : BaseRequest<UpgradeSlotSparringPitRequest, UpgradeSlotSparringPitResult>
{
	public DateTime TimeNow;

	public int SlotIndex;
}
