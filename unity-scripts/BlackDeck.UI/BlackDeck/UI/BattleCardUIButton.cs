namespace BlackDeck.UI;

public class BattleCardUIButton : DefaultButton
{
	public BattleCardUI UI { private get; set; }

	protected override ConfigEnums.SoundName SoundName => ConfigEnums.SoundName.MusicGame;
}
