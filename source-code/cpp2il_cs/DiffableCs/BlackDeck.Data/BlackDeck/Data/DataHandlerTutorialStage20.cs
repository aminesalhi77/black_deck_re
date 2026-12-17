namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerTutorialStage20 : DataHandlerBase<DataRequestTutorialStage20, DataResultTutorialReceiveLoot>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelEquipment, Boolean> <>9__0_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<DataModelEquipment, Boolean> <>9__0_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IConfigTutorialStage, IEnumerable`1<IDataLootConfig>> <>9__0_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataLootConfig, Boolean> <>9__0_3; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IConfigTutorialStage, IEnumerable`1<IDataLootConfig>> <>9__0_4; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IDataLootConfig, Boolean> <>9__0_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_0(DataModelEquipment e) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_1(DataModelEquipment e) { }

		[NullableContext(0)]
		internal IEnumerable<IDataLootConfig> <HandleRequest>b__0_2(IConfigTutorialStage t) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_3(IDataLootConfig l) { }

		[NullableContext(0)]
		internal IEnumerable<IDataLootConfig> <HandleRequest>b__0_4(IConfigTutorialStage t) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_5(IDataLootConfig l) { }

	}


	public DataHandlerTutorialStage20() { }

	protected virtual bool HandleRequest(DataRequestTutorialStage20 request, IDataRequestContext context) { }

}

