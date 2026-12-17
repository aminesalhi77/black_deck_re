namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AntiCheatConfig", menuName = "ScriptableObject/AntiCheat/AntiCheatConfig")]
public class AntiCheatConfig : BaseConfig, IAntiCheatConfig, IAutoConfigurable, IConfigServer
{
	[JsonProperty("Groups")]
	[Nullable(1)]
	[SerializeField]
	internal List<AntiCheatGroupConfig> groups; //Field offset: 0x18

	public AntiCheatConfig() { }

	[NullableContext(1)]
	public override JToken GetServerJson() { }

	public override void UpdateConfig(bool strict) { }

}

