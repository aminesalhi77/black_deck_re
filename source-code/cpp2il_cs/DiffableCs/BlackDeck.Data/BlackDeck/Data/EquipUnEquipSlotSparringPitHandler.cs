namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class EquipUnEquipSlotSparringPitHandler : DataHandlerBase<EquipUnEquipSlotSparringPitRequest, EquipUnEquipSlotSparringPitResult>
{

	public EquipUnEquipSlotSparringPitHandler() { }

	private int GetPitCardMoveTimeFromPrevious(DataPlayer dataPlayer, int slotIndex, bool isEquip, long nowTicks) { }

	private int GetPitChangedXpCardTimeFromPrevious(DataPlayer dataPlayer, int slotIndex, long nowTicks) { }

	protected virtual bool HandleRequest(EquipUnEquipSlotSparringPitRequest request, IDataRequestContext context) { }

	private void TriggerCardGainExp(IDataRequestContext context, EquipUnEquipSlotSparringPitRequest request, IDeckCard card, IGameRandom random, IGameTime time) { }

}

