using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class UpgradeParamEffect : BaseElement
{
	[SerializeField]
	private CanvasGroup effectCanvasGroup;

	[SerializeField]
	private Transform effectTransform;

	[Space]
	[SerializeField]
	private float firstActionDuration;

	[Header("Scale")]
	[SerializeField]
	private Vector3 maxScale;

	[SerializeField]
	private float defaultScaleDuration;

	[Header("Fade")]
	[SerializeField]
	private float fadeDelayDuration;

	[SerializeField]
	private float fadeOutDuration;

	private Sequence _effectSequence;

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
