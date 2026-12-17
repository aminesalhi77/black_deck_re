using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AdInterstitialConfig", menuName = "ScriptableObject/Ads/AdInterstitialConfig", order = 103)]
public class ConfigAdInterstitial : BaseConfig, IConfigAdInterstitial, IAutoConfigurable
{
	[SerializeField]
	internal List<ConfigAdInterstitialPlace> places;

	private Dictionary<string, ConfigAdInterstitialPlace> _placesCache;

	public IConfigAdInterstitialPlace GetPlace(string placeId)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
