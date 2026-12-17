using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface ITimeModuleSubTask
{
	UniTask Execute(DateTime timeUtc, CancellationToken cancellationToken);
}
