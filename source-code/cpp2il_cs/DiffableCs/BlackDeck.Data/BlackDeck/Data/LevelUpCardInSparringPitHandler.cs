namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class LevelUpCardInSparringPitHandler : DataHandlerBase<LevelUpCardInSparringPitRequest, LevelUpCardInSparringPitResult>
{

	public LevelUpCardInSparringPitHandler() { }

	private int GetPitChangedXpCardTimeFromPrevious(DataPlayer dataPlayer, int slotIndex, long nowTicks) { }

	protected virtual bool HandleRequest(LevelUpCardInSparringPitRequest request, IDataRequestContext context) { }

}

