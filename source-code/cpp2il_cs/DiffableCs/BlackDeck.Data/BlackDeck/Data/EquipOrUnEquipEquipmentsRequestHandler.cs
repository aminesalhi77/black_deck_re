namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class EquipOrUnEquipEquipmentsRequestHandler : DataHandlerBase<EquipOrUnEquipEquipmentsRequest, EquipOrUnEquipEquipmentsRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ulong equipmentId; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelEquipment e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_1
	{
		[Nullable(0)]
		public DataModelCard dataModelCard; //Field offset: 0x10

		public <>c__DisplayClass0_1() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__1(DataModelCard modelCard) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_2
	{
		[Nullable(0)]
		public DataModelCard changedCard; //Field offset: 0x10

		public <>c__DisplayClass0_2() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__2(DataModelDeck deck) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__3(KeyValuePair<String, List`1<IDataModelEquipment>> e) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__4(KeyValuePair<String, List`1<IDataModelEquipment>> e) { }

	}


	public EquipOrUnEquipEquipmentsRequestHandler() { }

	protected virtual bool HandleRequest(EquipOrUnEquipEquipmentsRequest request, IDataRequestContext context) { }

}

