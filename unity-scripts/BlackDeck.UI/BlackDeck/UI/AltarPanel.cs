using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class AltarPanel : PoolElement
{
	[SerializeField]
	private GodCard godCard;

	[SerializeField]
	private GameObject disabledState;

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text discriptionText;

	[SerializeField]
	private Image bgImage;

	[SerializeField]
	private GameObject infoPanel;

	[SerializeField]
	private GameObject emptyState;

	private Tween _canvasGroupTween;

	private IFeatureCardInfo _featureCardInfo;

	private IFeatureCardCollection _featureCardCollection;

	private const float FadeDuration = 0.3f;

	public GodCard GodCard => null;

	public int Index { get; private set; }

	public bool IsEmptyState { get; private set; }

	public override void OnCreate()
	{
	}

	public void Setup(ICardBase cardData, int index)
	{
	}

	public void SetupEmpty()
	{
	}

	public override void ResetElement()
	{
	}

	public void SetHide(bool isHide)
	{
	}

	private void OnDisabledState(CardDisabledState state)
	{
	}

	private void StopAnimations()
	{
	}

	private void SetupState()
	{
	}
}
