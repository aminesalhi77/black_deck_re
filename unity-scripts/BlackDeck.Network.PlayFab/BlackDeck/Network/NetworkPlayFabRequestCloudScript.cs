using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using PlayFab;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestCloudScript<TResult> : NetworkPlayFabRequest<TResult> where TResult : notnull, NetworkBackendResult, new()
{
	private readonly ISerializerPlugin _serializer;

	public NetworkParametersBase Parameters { get; private set; }

	public string FunctionName { get; private set; }

	public string SessionId { get; private set; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestCloudScript([NotNull] string functionName, [NotNull] string sessionId, [NotNull] NetworkParametersBase parameters, int attempts, NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<TResult> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
