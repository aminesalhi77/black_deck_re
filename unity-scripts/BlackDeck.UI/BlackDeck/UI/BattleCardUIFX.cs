using Coffee.UIEffects;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattleCardUIFX : IBattleCardUIFX
{
	private readonly BattleCardUI _ui;

	private readonly Image _cardEffectImage;

	private readonly UIDissolve _cardEffectUI;

	private Tween _effectTween;

	public BattleCardUIFX(BattleCardUI ui)
	{
	}

	public void SetStatusEffect(ConfigEnums.AbilityType type)
	{
	}

	public void SetDeadStatusEffect()
	{
	}

	public void SetEffectValue(float value)
	{
	}

	private void StatusEffectUpdate(float location, float speed = 0.5f)
	{
	}

	private void StatusEffectStop()
	{
	}

	public void StatusEffectReset()
	{
	}

	public void SetEffectTurns(int value)
	{
	}

	public void Deflect(BattleCardUIDeflectEffectType type)
	{
	}

	public void StartDaggerSwing(ConfigEnums.BattleTeamType selfTeamType, RectTransform rect)
	{
	}

	public void StopDaggerSwing()
	{
	}

	public void ResetElement()
	{
	}
}
