using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class WheelOfFortuneShineEffect : MonoBehaviour
{
	[SerializeField]
	private RectTransform[] targets;

	[SerializeField]
	private float delay;

	[SerializeField]
	private float duration;

	[SerializeField]
	private Vector3 from;

	[SerializeField]
	private Vector3 to;

	private Sequence _tween;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void SetStartPosition()
	{
	}
}
