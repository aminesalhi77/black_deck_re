namespace BlackDeck;

public interface IAdConfig
{

	public int AdResurrectAutoplayDelayMilliseconds
	{
		 get { } //Length: 0
	}

	public float AdResurrectMaxCardPowerRatio
	{
		 get { } //Length: 0
	}

	public int AfterBattleButtonsDelayMilliseconds
	{
		 get { } //Length: 0
	}

	public int RedealHideAutoplayDelayMilliseconds
	{
		 get { } //Length: 0
	}

	public int get_AdResurrectAutoplayDelayMilliseconds() { }

	public float get_AdResurrectMaxCardPowerRatio() { }

	public int get_AfterBattleButtonsDelayMilliseconds() { }

	public int get_RedealHideAutoplayDelayMilliseconds() { }

}

