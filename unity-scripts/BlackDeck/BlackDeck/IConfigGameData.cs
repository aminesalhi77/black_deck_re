namespace BlackDeck;

public interface IConfigGameData
{
	IConfigFightAnimationData FightAnimationDataConfig { get; }

	IAdConfig AdConfig { get; }

	IArenaPresetConfig ArenaPresetConfig { get; }
}
