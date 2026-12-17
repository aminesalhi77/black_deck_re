namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGameData
{

	public IAdConfig AdConfig
	{
		 get { } //Length: 0
	}

	public IArenaPresetConfig ArenaPresetConfig
	{
		 get { } //Length: 0
	}

	public IConfigFightAnimationData FightAnimationDataConfig
	{
		 get { } //Length: 0
	}

	public IAdConfig get_AdConfig() { }

	public IArenaPresetConfig get_ArenaPresetConfig() { }

	public IConfigFightAnimationData get_FightAnimationDataConfig() { }

}

