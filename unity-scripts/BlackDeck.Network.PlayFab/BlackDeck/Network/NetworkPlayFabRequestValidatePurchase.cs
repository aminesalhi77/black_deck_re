using System;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestValidatePurchase : NetworkPlayFabRequest<NetworkResultInventory>
{
	[Serializable]
	private class AndroidReceipt
	{
		[JsonProperty("Payload")]
		public string payload;
	}

	[Serializable]
	private sealed class iOSReceipt
	{
		[JsonProperty("Payload")]
		public string payload;

		[JsonProperty("Store")]
		public string store;

		[JsonProperty("TransactionId")]
		public string transactionId;
	}

	public IapTransaction Product { get; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestValidatePurchase([NotNull] IapTransaction transaction, NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultInventory> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
