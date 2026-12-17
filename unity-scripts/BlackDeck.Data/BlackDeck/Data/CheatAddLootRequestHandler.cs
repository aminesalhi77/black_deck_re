namespace BlackDeck.Data;

internal class CheatAddLootRequestHandler : DataHandlerBase<CheatAddLootRequest, CheatAddLootResult>
{
	private class CheatLootConfig : IDataLootConfig
	{
		public int Limit { get; set; }

		public ConfigEnums.LootMode Mode { get; set; }

		public string ParameterA { get; set; }

		public int ParameterB { get; set; }

		public int ParameterC { get; set; }
	}

	protected override bool HandleRequest(CheatAddLootRequest request, IDataRequestContext context)
	{
		return false;
	}
}
