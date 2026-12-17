namespace BlackDeck;

public interface IAdConfig
{
	int AfterBattleButtonsDelayMilliseconds { get; }

	int RedealHideAutoplayDelayMilliseconds { get; }

	int AdResurrectAutoplayDelayMilliseconds { get; }

	float AdResurrectMaxCardPowerRatio { get; }
}
