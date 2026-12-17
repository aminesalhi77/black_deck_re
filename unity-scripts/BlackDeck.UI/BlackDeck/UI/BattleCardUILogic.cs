using System.Collections.Generic;
using DG.Tweening;

namespace BlackDeck.UI;

public class BattleCardUILogic : IBattleCardUILogic
{
	private readonly BattleCardUI _ui;

	private Tween _infoPanelTween;

	private Tween _shieldTween;

	private Tween _fadeCardTween;

	private Tween _adResurrectTween;

	private Tween _lightTween;

	private Tween _blockTween;

	private Tween _blockShadowTween;

	public bool IsInfoShow { get; private set; }

	public bool IsShieldShow { get; private set; }

	public bool IsCardShow { get; private set; }

	public bool IsHighlight { get; private set; }

	public bool IsActive { get; private set; }

	public BattleCardUILogic(BattleCardUI ui)
	{
	}

	public void SetupAttackTypeIcon(string effectName, string attackTypeName, IReadOnlyList<string> effects)
	{
	}

	public void SetPatternIcon(ConfigEnums.AttackPattern attackPattern, int targetCount)
	{
	}

	public void SetCardLight(bool isLeader)
	{
	}

	public void UpdateHpValue(BigNumber value)
	{
	}

	public void UpdateHpColor(BigNumber value, ConfigEnums.CardTypes cardType)
	{
	}

	public void UpdateHpColorGrey()
	{
	}

	public void UpdateHpColorNormal()
	{
	}

	public void SetStateInfo(bool state)
	{
	}

	private void ShowInfo()
	{
	}

	private void HideInfo()
	{
	}

	private void StopInfoPanel()
	{
	}

	private void ResetInfoPanel()
	{
	}

	public void EnablePhaseOutCounter(bool isEnable)
	{
	}

	public void UpdatePhaseOutCounter(int leftTurns)
	{
	}

	public void EnableGodPhaseOutCounter(bool isEnable)
	{
	}

	public void UpdateGodPhaseOutCounter(int leftTurns)
	{
	}

	public void SetStateShield(bool state)
	{
	}

	private void ShowShield()
	{
	}

	private void HideShield()
	{
	}

	private void StopShieldTween()
	{
	}

	private void ResetShield()
	{
	}

	public void Show()
	{
	}

	public void Hide()
	{
	}

	private void StopFadeCard()
	{
	}

	private void ResetFadeCard()
	{
	}

	public void SetAdResurrectTimer(float delay)
	{
	}

	public void SetAdResurrectVariants(string[] cards)
	{
	}

	public void SetHighlight()
	{
	}

	public void SetUnhighlight()
	{
	}

	private void StopLight()
	{
	}

	private void ResetLight()
	{
	}

	public void SetCardActive()
	{
	}

	public void SetCardInactive()
	{
	}

	private void StopBlockCard()
	{
	}

	private void ResetBlockCard()
	{
	}

	private void ResetBlockInBattleCard()
	{
	}

	public void ShowBlockInBattle()
	{
	}

	public void UpdateAbilitiesIcons(IReadOnlyList<IBattleCardUIAbilityIconData> abilitiesIcons)
	{
	}

	public void ResetElement()
	{
	}
}
