using System;
using DG.Tweening;
using UnityEngine;

public class MapTransitionAnimation : MonoBehaviour
{
	[SerializeField]
	[Header("Settings")]
	[Header("Scheme: Close -> Await -> Open")]
	private float m_TimeClose;

	[SerializeField]
	private float m_TimeAwait;

	[SerializeField]
	private float m_TimeOpen;

	[SerializeField]
	private AnimationCurve m_CloseCurve;

	[SerializeField]
	private AnimationCurve m_OpenCurve;

	[SerializeField]
	[Header("Other")]
	private RectTransform m_LeftOpenPosition;

	[SerializeField]
	private RectTransform m_RightOpenPosition;

	[SerializeField]
	private RectTransform m_ClosePosition;

	[Space]
	[SerializeField]
	private RectTransform m_LeftBlind;

	[SerializeField]
	private RectTransform m_RightBlind;

	private Tween _tween1;

	private Tween _tween2;

	public void PlayTransition(Action callBack = null, float delay = 0f)
	{
	}

	private void Close(Action callBack = null, float delay = 0f)
	{
	}

	private void Open(Action callBack, float delay = 0f)
	{
	}
}
