namespace BlackDeck.Data;

internal class LevelUpCardInSparringPitHandler : DataHandlerBase<LevelUpCardInSparringPitRequest, LevelUpCardInSparringPitResult>
{
	protected override bool HandleRequest(LevelUpCardInSparringPitRequest request, IDataRequestContext context)
	{
		return false;
	}

	private int GetPitChangedXpCardTimeFromPrevious(DataPlayer dataPlayer, int slotIndex, long nowTicks)
	{
		return 0;
	}
}
