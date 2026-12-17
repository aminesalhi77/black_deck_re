namespace BlackDeck;

public interface IBattleWindow
{
	IBattleWindowFields Fields { get; }

	IBattleWindowAsset Asset { get; }

	IBattleWindowAnimation Animation { get; }

	IBattleWindowFX FX { get; }

	IBattleWindowLogic Logic { get; }

	IBattleWindowUtils Utils { get; }

	void ForceReset();
}
