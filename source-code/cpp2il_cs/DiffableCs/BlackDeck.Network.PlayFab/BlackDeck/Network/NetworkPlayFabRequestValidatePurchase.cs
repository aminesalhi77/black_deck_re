namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestValidatePurchase : NetworkPlayFabRequest<NetworkResultInventory>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkResultInventory> taskSourceSuccess; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <SendInternal>b__0(ValidateGooglePlayPurchaseResult resultPlayFab) { }

		internal void <SendInternal>b__1(PlayFabError error) { }

		internal void <SendInternal>b__2(ValidateIOSReceiptResult resultPlayFab) { }

		internal void <SendInternal>b__3(PlayFabError error) { }

	}

	[NullableContext(0)]
	private class AndroidReceipt
	{
		[JsonProperty("Payload")]
		[Nullable(1)]
		public string payload; //Field offset: 0x10

		public AndroidReceipt() { }

	}

	[Nullable(0)]
	private sealed class iOSReceipt
	{
		[JsonProperty("Payload")]
		public string payload; //Field offset: 0x10
		[JsonProperty("Store")]
		public string store; //Field offset: 0x18
		[JsonProperty("TransactionId")]
		public string transactionId; //Field offset: 0x20

		public iOSReceipt() { }

	}

	[CompilerGenerated]
	private readonly IapTransaction <Product>k__BackingField; //Field offset: 0x38

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public IapTransaction Product
	{
		[CompilerGenerated]
		 get { } //Length: 16
	}

	public NetworkPlayFabRequestValidatePurchase(IapTransaction transaction, NetworkPlayFabContext context) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	public IapTransaction get_Product() { }

	protected virtual void SendInternal(UniTaskCompletionSource<NetworkResultInventory> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

}

