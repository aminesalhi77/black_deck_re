namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigMiniGames", menuName = "ScriptableObject/Configs/MiniGames/ConfigMiniGames", order = 0)]
[Nullable(0)]
[NullableContext(1)]
internal class ConfigMiniGames : BaseConfig, IConfigMiniGames, IAutoConfigurable
{
	[SerializeField]
	private bool _isActive; //Field offset: 0x18
	[SerializeField]
	private int _withoutTutorialFingerPuzzleLevel; //Field offset: 0x1C
	[SerializeField]
	private ConfigMiniGame _configLoadingMiniGameClassic; //Field offset: 0x20
	[SerializeField]
	private ConfigMiniGame _configLoadingMiniGameMahjong; //Field offset: 0x28
	[SerializeField]
	private List<ConfigBattlePuzzle> _configBattlePuzzles; //Field offset: 0x30

	public override IReadOnlyList<IConfigBattlePuzzle> ConfigBattlePuzzles
	{
		 get { } //Length: 8
	}

	public override IConfigMiniGame ConfigLoadingMiniGameClassic
	{
		 get { } //Length: 8
	}

	public override IConfigMiniGame ConfigLoadingMiniGameMahjong
	{
		 get { } //Length: 8
	}

	public override bool IsActive
	{
		 get { } //Length: 8
	}

	public override int WithoutTutorialFingerPuzzleLevel
	{
		 get { } //Length: 8
	}

	public ConfigMiniGames() { }

	public override IReadOnlyList<IConfigBattlePuzzle> get_ConfigBattlePuzzles() { }

	public override IConfigMiniGame get_ConfigLoadingMiniGameClassic() { }

	public override IConfigMiniGame get_ConfigLoadingMiniGameMahjong() { }

	public override bool get_IsActive() { }

	public override int get_WithoutTutorialFingerPuzzleLevel() { }

	internal static List<ConfigStepMiniGame> ReadClassicSteps(IReadOnlyList<String> columns, int gameConfigStartIndex) { }

	internal static List<ConfigStepMiniGame> ReadMahjongSteps(IReadOnlyList<String> columns, int gameConfigStartIndex) { }

	public override void UpdateConfig(bool strict) { }

}

