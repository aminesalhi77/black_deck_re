namespace BlackDeck.Data;

internal class DataHandlerUpdateCircleTimer : DataHandlerBase<DataRequestUpdateCircleTimer, DataResultUpdateCircleTimer>
{
	protected override bool HandleRequest(DataRequestUpdateCircleTimer request, IDataRequestContext context)
	{
		return false;
	}

	private void UpdateGodsTopStatistics(IDataRequestContext context, DataPlayer player, IGameRandom random)
	{
	}
}
