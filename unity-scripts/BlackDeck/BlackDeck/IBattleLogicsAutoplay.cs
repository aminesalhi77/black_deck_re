using System;

namespace BlackDeck;

public interface IBattleLogicsAutoplay
{
	bool AutoPlayEnable { get; }

	event Action OnBattleSpeedChanged;

	void SetStateAutoplayButton(bool state, bool animation = true, bool sendAnalytics = true);

	void StopAutoplay();

	void BlockAutoplay();

	void OnAutoplayButtonClick();

	void OnXSpeedButtonClick();

	int GetBattleSpeed();

	int GetDisplayableSpeed();

	void Reset();

	void CancelAutoplay();

	void RestorePlayerSettings();
}
