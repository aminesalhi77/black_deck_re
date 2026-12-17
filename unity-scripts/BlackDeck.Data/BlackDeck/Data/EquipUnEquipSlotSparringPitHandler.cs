namespace BlackDeck.Data;

internal class EquipUnEquipSlotSparringPitHandler : DataHandlerBase<EquipUnEquipSlotSparringPitRequest, EquipUnEquipSlotSparringPitResult>
{
	protected override bool HandleRequest(EquipUnEquipSlotSparringPitRequest request, IDataRequestContext context)
	{
		return false;
	}

	private void TriggerCardGainExp(IDataRequestContext context, EquipUnEquipSlotSparringPitRequest request, IDeckCard card, IGameRandom random, IGameTime time)
	{
	}

	private int GetPitChangedXpCardTimeFromPrevious(DataPlayer dataPlayer, int slotIndex, long nowTicks)
	{
		return 0;
	}

	private int GetPitCardMoveTimeFromPrevious(DataPlayer dataPlayer, int slotIndex, bool isEquip, long nowTicks)
	{
		return 0;
	}
}
