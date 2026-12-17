namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ArenaPresetConfig", menuName = "ScriptableObject/Configs/ArenaPresetConfig", order = 0)]
[Nullable(0)]
[NullableContext(1)]
public class ArenaPresetConfig : BaseConfig, IArenaPresetConfig
{
	[SerializeField]
	private int presetBattlesCount; //Field offset: 0x18
	[SerializeField]
	private List<String> presetDecksJson; //Field offset: 0x20

	public override int PresetBattlesCount
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> PresetDecksJson
	{
		 get { } //Length: 8
	}

	public ArenaPresetConfig() { }

	public override int get_PresetBattlesCount() { }

	public override IReadOnlyList<String> get_PresetDecksJson() { }

}

