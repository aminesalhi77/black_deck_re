using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class WindowVictoryMiniGame : AnimationBaseWindow<WindowDataVictoryMiniGame>
{
	[SerializeField]
	[Header("Main")]
	private Image _baseBackground;

	[SerializeField]
	private CanvasGroup _defaultBackground;

	[SerializeField]
	[Space]
	private DefaultButton _continueButton;

	[SerializeField]
	private CanvasGroup _continueButtonCanvas;

	[SerializeField]
	[Space]
	protected CanvasGroup _infoPanel;

	[SerializeField]
	private LootPanel _lootPanel;

	[Header("Ribbon")]
	[SerializeField]
	private RectTransform _ribbonRect;

	[SerializeField]
	private TMP_Text _ribbonText;

	[SerializeField]
	private Image _ribbonShadow;

	[SerializeField]
	private Image _ribbonLine;

	[SerializeField]
	private CanvasGroup _ribbonFX;

	[SerializeField]
	private AnimationCurve _animationCurve;

	[Space]
	[SerializeField]
	private RectTransform _swordRightRect;

	[SerializeField]
	private RectTransform _swordLeftRect;

	[Space]
	[SerializeField]
	private List<Vector2> _swordsStartPos;

	[SerializeField]
	private List<Vector2> _swordsFinishPos;

	private const float RIBBON_TARGET_POSITION_Y = 530f;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void OnBack()
	{
	}

	private void ContinueClickHandler()
	{
	}

	protected override void PlayAnimation()
	{
	}

	private void AnimationStage1()
	{
	}

	private void AnimationStage2()
	{
	}

	private void AnimationStage3()
	{
	}

	private void AnimationStage4()
	{
	}

	private void AnimationStage5()
	{
	}

	private void AnimationStage6()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void ResetRibbon()
	{
	}
}
