using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck.Data;

internal class CheatArenaUnclaimedRewardHandler : DataHandlerAsyncBase<CheatArenaUnclaimedRewardRequest, CheatArenaUnclaimedRewardResult>
{
	protected override UniTask<bool> HandleRequest(CheatArenaUnclaimedRewardRequest request, IDataRequestContext context, CancellationToken token)
	{
		return default;
	}
}
