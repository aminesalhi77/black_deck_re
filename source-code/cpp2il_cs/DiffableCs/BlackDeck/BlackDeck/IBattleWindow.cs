namespace BlackDeck;

[NullableContext(1)]
public interface IBattleWindow
{

	public IBattleWindowAnimation Animation
	{
		 get { } //Length: 0
	}

	public IBattleWindowAsset Asset
	{
		 get { } //Length: 0
	}

	public IBattleWindowFields Fields
	{
		 get { } //Length: 0
	}

	public IBattleWindowFX FX
	{
		 get { } //Length: 0
	}

	public IBattleWindowLogic Logic
	{
		 get { } //Length: 0
	}

	public IBattleWindowUtils Utils
	{
		 get { } //Length: 0
	}

	public void ForceReset() { }

	public IBattleWindowAnimation get_Animation() { }

	public IBattleWindowAsset get_Asset() { }

	public IBattleWindowFields get_Fields() { }

	public IBattleWindowFX get_FX() { }

	public IBattleWindowLogic get_Logic() { }

	public IBattleWindowUtils get_Utils() { }

}

