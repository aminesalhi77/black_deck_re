using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigSubscribe", menuName = "ScriptableObject/Configs/ConfigSubscribe")]
public class ConfigSubscribe : BaseConfig, IConfigSubscribe
{
	[SerializeField]
	private ConfigSubscription[] subscriptions;

	private Dictionary<string, IConfigSubscription>? _subscriptionsMap;

	public IReadOnlyList<IConfigSubscription> Subscriptions => null;

	public bool TryGetSubscriptionById(string subscriptionId, out IConfigSubscription configSubscription)
	{
		configSubscription = null;
		return false;
	}
}
