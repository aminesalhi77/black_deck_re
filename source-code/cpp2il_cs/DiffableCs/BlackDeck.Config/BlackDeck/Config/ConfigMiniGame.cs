namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigMiniGame", menuName = "ScriptableObject/Configs/MiniGames/ConfigMiniGame", order = 0)]
[Nullable(0)]
[NullableContext(1)]
internal class ConfigMiniGame : BaseConfig, IConfigMiniGame, ISerializationCallbackReceiver
{
	[SerializeField]
	private bool _closable; //Field offset: 0x18
	[SerializeField]
	private ConfigCardMiniGame _allyCard; //Field offset: 0x20
	[SerializeField]
	private List<ConfigStepMiniGame> _steps; //Field offset: 0x28
	[SerializeField]
	private List<DataLootConfig> _reward; //Field offset: 0x30
	[SerializeField]
	private MiniGameMode _mode; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private List<String> _stepsRaw; //Field offset: 0x40

	public override IConfigCardMiniGame AllyCard
	{
		 get { } //Length: 8
	}

	public override bool Closable
	{
		 get { } //Length: 8
	}

	public override MiniGameMode Mode
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataLootConfig> Reward
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigStepMiniGame> Steps
	{
		 get { } //Length: 8
	}

	public ConfigMiniGame() { }

	public override IConfigCardMiniGame get_AllyCard() { }

	public override bool get_Closable() { }

	public override MiniGameMode get_Mode() { }

	public override IReadOnlyList<IDataLootConfig> get_Reward() { }

	public override IReadOnlyList<IConfigStepMiniGame> get_Steps() { }

	internal void Initialize(ConfigCardMiniGame allyCard, List<ConfigStepMiniGame> steps, List<DataLootConfig> reward, bool closable, MiniGameMode mode) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

