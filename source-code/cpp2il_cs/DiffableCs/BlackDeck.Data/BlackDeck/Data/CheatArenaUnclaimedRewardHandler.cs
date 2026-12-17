namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class CheatArenaUnclaimedRewardHandler : DataHandlerAsyncBase<CheatArenaUnclaimedRewardRequest, CheatArenaUnclaimedRewardResult>
{

	public CheatArenaUnclaimedRewardHandler() { }

	protected virtual UniTask<Boolean> HandleRequest(CheatArenaUnclaimedRewardRequest request, IDataRequestContext context, CancellationToken token) { }

}

