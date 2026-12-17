using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using PlayFab;
using PlayFab.ClientModels;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestProfileDelete : NetworkPlayFabRequest<NetworkResultEmpty>
{
	private readonly ISerializerPlugin _serializer;

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestProfileDelete(NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	private void Unlink(IReadOnlyList<ConfigEnums.LoginProviderType> providerTypes, int index, UserAccountInfo info, Action callbackSuccess, IResolvePromise<NetworkError> taskSourceError)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
