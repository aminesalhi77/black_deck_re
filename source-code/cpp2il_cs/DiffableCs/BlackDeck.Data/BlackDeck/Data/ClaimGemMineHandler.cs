namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class ClaimGemMineHandler : DataHandlerBase<ClaimGemMineRequest, ClaimGemMineResult>
{

	public ClaimGemMineHandler() { }

	protected virtual bool HandleRequest(ClaimGemMineRequest request, IDataRequestContext context) { }

	private void ResetTimer(IConfig config, DataPlayer playerData, int addResourceCount, TimeSpan passedTime, DateTime timeNow) { }

}

