namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "GameDataConfig", menuName = "ScriptableObject/Configs/GameDataConfig", order = 0)]
[Nullable(0)]
[NullableContext(1)]
internal class GameDataConfig : BaseConfig, IConfigGameData
{
	[FormerlySerializedAs("adTimingConfig")]
	[Header("GameData")]
	[SerializeField]
	private AdConfig adConfig; //Field offset: 0x18
	[SerializeField]
	private FightAnimationDataConfig fightAnimationDataConfig; //Field offset: 0x20
	[SerializeField]
	private ArenaPresetConfig arenaPresetConfig; //Field offset: 0x28

	public override IAdConfig AdConfig
	{
		 get { } //Length: 8
	}

	public override IArenaPresetConfig ArenaPresetConfig
	{
		 get { } //Length: 8
	}

	public override IConfigFightAnimationData FightAnimationDataConfig
	{
		 get { } //Length: 8
	}

	public GameDataConfig() { }

	public override IAdConfig get_AdConfig() { }

	public override IArenaPresetConfig get_ArenaPresetConfig() { }

	public override IConfigFightAnimationData get_FightAnimationDataConfig() { }

}

