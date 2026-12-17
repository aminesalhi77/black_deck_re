namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigSubscribe", menuName = "ScriptableObject/Configs/ConfigSubscribe")]
[Nullable(0)]
[NullableContext(1)]
public class ConfigSubscribe : BaseConfig, IConfigSubscribe
{
	[SerializeField]
	private ConfigSubscription[] subscriptions; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, IConfigSubscription> _subscriptionsMap; //Field offset: 0x20

	public override IReadOnlyList<IConfigSubscription> Subscriptions
	{
		 get { } //Length: 8
	}

	public ConfigSubscribe() { }

	public override IReadOnlyList<IConfigSubscription> get_Subscriptions() { }

	public override bool TryGetSubscriptionById(string subscriptionId, out IConfigSubscription configSubscription) { }

}

