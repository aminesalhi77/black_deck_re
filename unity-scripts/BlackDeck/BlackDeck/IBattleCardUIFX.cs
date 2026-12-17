using UnityEngine;

namespace BlackDeck;

public interface IBattleCardUIFX
{
	void SetStatusEffect(ConfigEnums.AbilityType type);

	void SetDeadStatusEffect();

	void SetEffectValue(float value);

	void StatusEffectReset();

	void SetEffectTurns(int value);

	void Deflect(BattleCardUIDeflectEffectType type);

	void StartDaggerSwing(ConfigEnums.BattleTeamType selfTeamType, RectTransform rect);

	void StopDaggerSwing();
}
