namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildLevel", menuName = "ScriptableObject/Guilds/ConfigGuildLevel", order = 103)]
public class ConfigGuildLevel : BaseConfig, IConfigGuildLevel, IAutoConfigurable
{
	[Nullable(1)]
	[SerializeField]
	internal List<ConfigGuildLevelData> configGuildLevelDatas; //Field offset: 0x18

	[Nullable(1)]
	public override IReadOnlyList<IConfigGuildLevelData> ConfigGuildLevelDatas
	{
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public ConfigGuildLevel() { }

	[NullableContext(1)]
	public override IReadOnlyList<IConfigGuildLevelData> get_ConfigGuildLevelDatas() { }

	public override int GetCurrentLevelExp(int currentLevel) { }

	public override int GetGuildLevel(int currentExp) { }

	public override int GetMaxExp() { }

	public override int GetNextLevelExp(int currentLevel) { }

	public override bool IsMaxGuildLevel(int currentLevel) { }

	public override void UpdateConfig(bool strict) { }

}

