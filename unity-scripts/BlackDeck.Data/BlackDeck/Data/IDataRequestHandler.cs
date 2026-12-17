using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck.Data;

public interface IDataRequestHandler
{
	UniTask<bool> HandleRequest(IDataRequest request, IDataRequestContext context, CancellationToken token);
}
