using System;
using UnityEngine;

namespace BlackDeck;

public interface IBattleWindowAnimation
{
	void BaseAttack(IBattleCardUI attackCardUI, IBattleCardUI targetCardUI, ConfigEnums.BattleTeamType attackCardTeamType, Action onCompleteHit, Action onCompleteFull);

	void RangedAttack(IBattleCardUI attackCardUI, IBattleCardUI targetCardUI, ConfigEnums.BattleTeamType attackCardTeamType, ConfigEnums.ParticleArrowType type, Action onCompleteHit, Action onCompleteFull);

	void AttackScale(IBattleCardUI cardUI, float duration);

	void EffectArrow(RectTransform start, RectTransform finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false);

	void EffectArrow(Vector3 start, Vector3 finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false);

	void ScaleShakeAnimation(IBattleCardUI cardUI);

	void ShakeUI(bool full = true);

	void ShakeUIGuildBossAttack();

	void MoveToPositionFast(IBattleCardUI cardUI);
}
