using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class AdResurrectEffect : BaseElement
{
	[SerializeField]
	private float rotation;

	[SerializeField]
	private float duration;

	[SerializeField]
	private Vector2 scale;

	[SerializeField]
	private Vector2 shineAlpha;

	[SerializeField]
	private Ease ease;

	[Space]
	[SerializeField]
	private float shineRotationDuration;

	[Space]
	[SerializeField]
	private float cardChangeDuration;

	[SerializeField]
	private float cardChangeDelay;

	[Space]
	[SerializeField]
	private Image shineImg;

	[SerializeField]
	private Transform buttonTransform;

	[Space]
	[SerializeField]
	private DownloadImage cardTop;

	[SerializeField]
	private DownloadImage cardBottom;

	private Sequence _buttonTweenSequence;

	private Tween _shineRotationTween;

	private Sequence _cardTweenSequence;

	private string[] _cards;

	private int _cardId;

	public void SetupCardVariants(string[] cards)
	{
	}

	public override void ResetElement()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private int GetNextCardID()
	{
		return 0;
	}

	private void UpdateTopCard()
	{
	}

	private void UpdateBottomCard()
	{
	}
}
