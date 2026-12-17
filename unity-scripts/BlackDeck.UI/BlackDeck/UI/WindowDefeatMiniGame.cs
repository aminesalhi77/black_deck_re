using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class WindowDefeatMiniGame : AnimationBaseWindow<WindowDataDefeatMiniGame>
{
	[Header("Main")]
	[SerializeField]
	private CanvasGroup _background;

	[SerializeField]
	[Space]
	private DefaultButton _closeButton;

	[SerializeField]
	private DefaultButton _replayButton;

	[SerializeField]
	private CanvasGroup _replayButtonCanvas;

	[SerializeField]
	[Header("Ribbon")]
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

	[SerializeField]
	private RectTransform _penaltyIconRect;

	private const float RIBBON_TARGET_POSITION_Y = 300f;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public override void Show(bool animated = true, bool noUseTimeScale = false)
	{
	}

	public override void OnBack()
	{
	}

	private void CloseClickHandler()
	{
	}

	private void ReplayClickHandler()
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

	protected override void ResetWindow()
	{
	}

	private void ResetRibbon()
	{
	}
}
