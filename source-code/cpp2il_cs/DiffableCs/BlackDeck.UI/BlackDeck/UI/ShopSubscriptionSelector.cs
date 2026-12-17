namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ShopSubscriptionSelector : BaseElement
{
	[SerializeField]
	private bool isComparative; //Field offset: 0x30
	[SerializeField]
	private ShopSubscriptionInfo[] subscriptionsView; //Field offset: 0x38

	public ShopSubscriptionSelector() { }

	public virtual void ResetElement() { }

	public void Setup(IReadOnlyList<IConfigSubscription> subscriptionsConfig) { }

}

