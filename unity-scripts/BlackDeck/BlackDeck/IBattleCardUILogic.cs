using System.Collections.Generic;

namespace BlackDeck;

public interface IBattleCardUILogic
{
	bool IsInfoShow { get; }

	bool IsShieldShow { get; }

	bool IsCardShow { get; }

	bool IsHighlight { get; }

	bool IsActive { get; }

	void SetupAttackTypeIcon(string effectName, string attackTypeName, IReadOnlyList<string> effects);

	void SetPatternIcon(ConfigEnums.AttackPattern attackPattern, int targetCount);

	void SetCardLight(bool isLeader);

	void UpdateHpValue(BigNumber value);

	void UpdateHpColor(BigNumber value, ConfigEnums.CardTypes cardType);

	void UpdateHpColorGrey();

	void UpdateHpColorNormal();

	void SetStateInfo(bool state);

	void SetAdResurrectTimer(float delay);

	void SetAdResurrectVariants(string[] cards);

	void EnablePhaseOutCounter(bool isEnable);

	void UpdatePhaseOutCounter(int leftDuration);

	void EnableGodPhaseOutCounter(bool isEnable);

	void UpdateGodPhaseOutCounter(int leftDuration);

	void SetStateShield(bool state);

	void Show();

	void Hide();

	void SetHighlight();

	void SetUnhighlight();

	void SetCardActive();

	void SetCardInactive();

	void ShowBlockInBattle();

	void UpdateAbilitiesIcons(IReadOnlyList<IBattleCardUIAbilityIconData> abilitiesIcons);
}
