using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;

namespace BlackDeck;

public interface INetwork : IModuleInitialize, IModule
{
	[NotNull]
	NetworkBackendApi API { get; }

	[NotNull]
	NetworkBackendApi PlayFab { get; }

	[NotNull]
	NetworkBackendApi Nakama { get; }

	NetworkContext Context { get; }

	event Action<NetworkEventType, IError> OnNetworkEvent;

	UniTask<TRequest> RequestStart<TRequest>(TRequest request, CancellationToken token) where TRequest : notnull, INetworkRequest;

	UniTask<TRequest> RequestStartNoQueue<TRequest>(TRequest request, CancellationToken token) where TRequest : notnull, INetworkRequest;

	void SetContext(NetworkContext context);

	void Setup();
}
