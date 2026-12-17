namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureSubscribe : IFeature
{

	public event Action OnSubscribeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsCanceled
	{
		 get { } //Length: 0
	}

	public bool IsSubscribe
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigSubscription> Subscriptions
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnSubscribeChanged(Action value) { }

	public void CancelSubscribe() { }

	public bool get_IsCanceled() { }

	public bool get_IsSubscribe() { }

	public IReadOnlyList<IConfigSubscription> get_Subscriptions() { }

	public int GetActivePurchaseOption(IConfigSubscription configSubscription) { }

	public void Initialize() { }

	public bool IsSubscriptionActive(string subscriptionId) { }

	public void OpenSubscriptionSelector(WindowOpenWhen condition = 0) { }

	public void OpenSubscriptionSelector(string subscriptionId, WindowOpenWhen condition = 0) { }

	[NullableContext(0)]
	public UniTask<Boolean> PurchaseSubscribe(string purchaseId) { }

	[CompilerGenerated]
	public void remove_OnSubscribeChanged(Action value) { }

	public void RestoreSubscribe() { }

	public bool TryGetActiveSubscription(out IConfigSubscription configSubscription) { }

	public bool TryGetSubscriptionConfigByProductId(string productId, out IConfigSubscription configSubscription) { }

}

