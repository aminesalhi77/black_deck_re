namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerArenaRefreshBotPreset : DataHandlerBase<DataRequestArenaRefreshBotPreset, DataResultArenaRefreshBotPreset>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Converter<IDataModelArenaPlayer, DataModelArenaPlayer> <>9__0_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<DataModelArenaPlayer> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <GeneratePresetEnemies>b__1_0(DataModelArenaPlayer playerFirst, DataModelArenaPlayer playerSecond) { }

		[NullableContext(0)]
		internal DataModelArenaPlayer <HandleRequest>b__0_0(IDataModelArenaPlayer l) { }

	}


	public DataHandlerArenaRefreshBotPreset() { }

	private void GeneratePresetEnemies(DataRequestArenaRefreshBotPreset request, IDataRequestContext context, DataRootModelArena playerArena, IGameRandom random) { }

	protected virtual bool HandleRequest(DataRequestArenaRefreshBotPreset request, IDataRequestContext context) { }

}

