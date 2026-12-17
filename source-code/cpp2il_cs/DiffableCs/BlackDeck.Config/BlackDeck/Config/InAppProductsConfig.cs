namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
public class InAppProductsConfig : IInAppProductsConfig, IConfigServer
{
	[JsonProperty]
	private InAppPrices[] inAppPricesList; //Field offset: 0x10
	[JsonProperty]
	private String[] inSubscribePricesList; //Field offset: 0x18
	[JsonIgnore]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private HashSet<String> _subscriptionHashSet; //Field offset: 0x20

	[JsonIgnore]
	public override IReadOnlyList<IInAppPrices> InAppPricesList
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IEnumerable<String> SubscriptionProductsId
	{
		 get { } //Length: 8
	}

	[JsonConstructor]
	public InAppProductsConfig() { }

	public InAppProductsConfig(IEnumerable<InAppPrices> inAppPrices, IEnumerable<String> inSubscribePrices) { }

	public override IReadOnlyList<IInAppPrices> get_InAppPricesList() { }

	public override IEnumerable<String> get_SubscriptionProductsId() { }

	public override JToken GetServerJson() { }

	public override bool IsSubscriptionProduct(string productId) { }

}

