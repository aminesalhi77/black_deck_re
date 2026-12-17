namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class GodsDeckEquipUnEquipCardsRequestHandler : DataHandlerBase<GodsDeckEquipUnEquipRequest, GodsDeckEquipUnEquipRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, Boolean> <>9__0_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<String, Boolean> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_0(string c) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_1(string c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public string selectedDeck; //Field offset: 0x10
		[Nullable(0)]
		public GodsDeckEquipUnEquipRequest request; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_1
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public KeyValuePair<DeckCardEquipUnEquip, List`1<String>> changedCards; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass0_0 CS$<>8__locals1; //Field offset: 0x20

		public <>c__DisplayClass0_1() { }

		[NullableContext(0)]
		internal DataEventAnalyticsCustom <HandleRequest>b__2(string cardId) { }

	}


	public GodsDeckEquipUnEquipCardsRequestHandler() { }

	protected virtual bool HandleRequest(GodsDeckEquipUnEquipRequest request, IDataRequestContext context) { }

}

