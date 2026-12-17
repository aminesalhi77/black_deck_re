using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class ClockAnimation : MonoBehaviour
{
	[Space]
	[SerializeField]
	private bool startAtOnce;

	[Space]
	[SerializeField]
	private RectTransform clockRectBig;

	[SerializeField]
	private RectTransform clockRectSmall;

	private Tween _moveClockRectBig;

	private Tween _moveClockRectSmall;

	private void Start()
	{
	}

	public void StartClock()
	{
	}

	public void Stop()
	{
	}

	private void OnDestroy()
	{
	}
}
