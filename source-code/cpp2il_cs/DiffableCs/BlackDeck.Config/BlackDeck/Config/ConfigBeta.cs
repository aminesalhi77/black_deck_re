namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigBeta", menuName = "ScriptableObject/ConfigBeta", order = 104)]
public class ConfigBeta : BaseConfig, IConfigBeta, IConfigServer, IAutoConfigurable
{
	[JsonProperty("is_beta_available")]
	[SerializeField]
	internal bool isBetaAvailable; //Field offset: 0x18
	[JsonProperty("beta_available_version")]
	[Nullable(1)]
	[SerializeField]
	internal string betaAvailableVersion; //Field offset: 0x20
	[JsonProperty("device_ids")]
	[Nullable(1)]
	[SerializeField]
	internal List<String> deviceIds; //Field offset: 0x28

	public ConfigBeta() { }

	[NullableContext(1)]
	public override JToken GetServerJson() { }

	public override void UpdateConfig(bool strict) { }

}

