namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class UpgradeSlotSparringPitRequest : BaseRequest<UpgradeSlotSparringPitRequest, UpgradeSlotSparringPitResult>
{
	public DateTime TimeNow; //Field offset: 0x48
	public int SlotIndex; //Field offset: 0x50

	public UpgradeSlotSparringPitRequest() { }

}

