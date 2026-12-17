using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class WheelOfFortuneWing : MonoBehaviour
{
	[SerializeField]
	private Vector3 endValue;

	[SerializeField]
	private float duration;

	[SerializeField]
	private AnimationCurve curve;

	private Quaternion _defaultRotation;

	private Tween _tween;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}
