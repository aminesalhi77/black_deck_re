using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck.Data;

public interface IDataRequestContext : IDataContext
{
	UniTask ProcessHandler<T>(T request, IDataRequest parent, CancellationToken token) where T : class, IDataRequest;
}
