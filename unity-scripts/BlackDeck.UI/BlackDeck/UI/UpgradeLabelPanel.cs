using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class UpgradeLabelPanel : BaseElement
{
	[SerializeField]
	private CanvasGroup canvasGroup;

	[Space]
	[SerializeField]
	private float firstActionDuration;

	[Header("Scale")]
	[SerializeField]
	private Vector3 maxScale;

	[SerializeField]
	private float defaultScaleDuration;

	[SerializeField]
	[Header("Fade")]
	private float fadeDelayDuration;

	[SerializeField]
	private float fadeOutDuration;

	[Header("Move")]
	[SerializeField]
	private float yEndPosition;

	[SerializeField]
	private float moveDuration;

	private Sequence _animationSequence;

	public bool IsActiveAnimation { get; private set; }

	public void PlayAnimation()
	{
	}

	public override void ResetElement()
	{
	}

	private void ResetAnimation()
	{
	}
}
