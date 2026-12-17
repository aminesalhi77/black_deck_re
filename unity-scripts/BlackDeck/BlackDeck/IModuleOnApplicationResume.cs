using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IModuleOnApplicationResume : IModule
{
	UniTask OnApplicationResume(CancellationToken token);
}
