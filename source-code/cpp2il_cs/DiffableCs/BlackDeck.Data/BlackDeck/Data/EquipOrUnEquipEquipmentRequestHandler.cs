namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class EquipOrUnEquipEquipmentRequestHandler : DataHandlerBase<EquipOrUnEquipEquipmentRequest, EquipOrUnEquipEquipmentRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ulong equipmentUnEquipId; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelEquipment e) { }

	}


	public EquipOrUnEquipEquipmentRequestHandler() { }

	private static List<DataModelCard> GetCards(IDataRequestContext context, IEnumerable<String> cardsIds) { }

	private DataModelDeck GetDeckByCardId(string cardId, IDataRequestContext context) { }

	protected virtual bool HandleRequest(EquipOrUnEquipEquipmentRequest request, IDataRequestContext context) { }

}

