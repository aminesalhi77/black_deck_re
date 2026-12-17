using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class BattleWindowAnimation : IBattleWindowAnimation
{
	private const float Epsilon = 0.0001f;

	private IConfigFightAnimationData _config;

	private readonly List<Tween> _animations;

	private bool _cameraIsShake;

	public BattleWindowFields Fields { private get; set; }

	public BattleWindowLogic Logic { private get; set; }

	public void ResetElement()
	{
	}

	public void Setup(IConfigFightAnimationData config)
	{
	}

	private Tweener AddAnimation(Tweener animation)
	{
		return null;
	}

	private void RemoveFinishedAnimations()
	{
	}

	public void MoveToPositionFast(IBattleCardUI cardUI)
	{
	}

	public void MoveToPosition(IBattleCardUI cardUI, ConfigEnums.BattleTeamType cardTeamType, float duration, float startAngle, Action onStart, Action onFinish)
	{
	}

	public void BaseAttack(IBattleCardUI attackCardUI, IBattleCardUI targetCardUI, ConfigEnums.BattleTeamType attackCardTeamType, Action onCompleteHit, Action onCompleteFull)
	{
	}

	public void RangedAttack(IBattleCardUI attackCardUI, IBattleCardUI targetCardUI, ConfigEnums.BattleTeamType attackCardTeamType, ConfigEnums.ParticleArrowType type, Action onCompleteHit, Action onCompleteFull)
	{
	}

	public void AttackScale(IBattleCardUI cardUI, float duration)
	{
	}

	public void EffectArrow(RectTransform start, RectTransform finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false)
	{
	}

	public void EffectArrow(Vector3 start, Vector3 finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false)
	{
	}

	public void ScaleShakeAnimation(IBattleCardUI cardUI)
	{
	}

	public void ShakeUI(bool full = true)
	{
	}

	public void ShakeUIGuildBossAttack()
	{
	}

	private void ResetWindowPosition()
	{
	}

	private ArrowsParticlesUI CreateArrow(Transform parent, Vector3 start, Vector3 finish)
	{
		return null;
	}
}
