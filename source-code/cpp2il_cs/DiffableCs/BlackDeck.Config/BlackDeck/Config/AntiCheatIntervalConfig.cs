namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AntiCheatIntervalConfig", menuName = "ScriptableObject/AntiCheat/AntiCheatIntervalConfig")]
public class AntiCheatIntervalConfig : BaseConfig, IAntiCheatIntervalConfig, IAutoConfigurable
{
	[JsonProperty("Items")]
	[Nullable(1)]
	[SerializeField]
	internal List<ItemMap> items; //Field offset: 0x18

	public AntiCheatIntervalConfig() { }

	public override void UpdateConfig(bool strict) { }

}

