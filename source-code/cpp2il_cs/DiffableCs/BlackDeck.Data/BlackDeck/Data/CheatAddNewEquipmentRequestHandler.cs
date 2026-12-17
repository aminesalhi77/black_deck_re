namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class CheatAddNewEquipmentRequestHandler : DataHandlerBase<CheatAddNewEquipmentRequest, CheatAddNewEquipmentRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigItemGenerationDefinition, Boolean> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_0(IConfigItemGenerationDefinition item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public CheatAddNewEquipmentRequest request; //Field offset: 0x10
		[Nullable(0)]
		public Func<IConfigSetEquipment, Boolean> <>9__1; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__1(IConfigSetEquipment s) { }

	}


	public CheatAddNewEquipmentRequestHandler() { }

	protected virtual bool HandleRequest(CheatAddNewEquipmentRequest request, IDataRequestContext context) { }

}

