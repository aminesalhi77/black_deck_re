using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface ITime : IModuleInitialize, IModule
{
	DateTime TimeLocal { get; }

	DateTime TimeUtc { get; }

	void AddTask(ITimeModuleTask timeModuleTask);

	void RemoveTask(ITimeModuleTask timeModuleTask);

	UniTask ForceUpdate(DateTime time, CancellationToken cancellationToken);

	UniTask InitData(CancellationToken cancellationToken);
}
