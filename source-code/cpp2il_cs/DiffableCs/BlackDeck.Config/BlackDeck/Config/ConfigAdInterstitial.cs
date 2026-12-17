namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AdInterstitialConfig", menuName = "ScriptableObject/Ads/AdInterstitialConfig", order = 103)]
public class ConfigAdInterstitial : BaseConfig, IConfigAdInterstitial, IAutoConfigurable
{
	[Nullable(1)]
	[SerializeField]
	internal List<ConfigAdInterstitialPlace> places; //Field offset: 0x18
	[Nullable(1)]
	private Dictionary<String, ConfigAdInterstitialPlace> _placesCache; //Field offset: 0x20

	public ConfigAdInterstitial() { }

	[NullableContext(1)]
	public override IConfigAdInterstitialPlace GetPlace(string placeId) { }

	public override void UpdateConfig(bool strict) { }

}

