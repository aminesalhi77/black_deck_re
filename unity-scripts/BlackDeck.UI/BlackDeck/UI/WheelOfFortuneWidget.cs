using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class WheelOfFortuneWidget : MonoBehaviour
{
	[SerializeField]
	private RectTransform wheel;

	[SerializeField]
	private RectTransform wingRight;

	[SerializeField]
	private RectTransform wingLeft;

	[SerializeField]
	private Image winSector;

	private IFeatureWheelOfFortune _featureWheelOfFortune;

	private IFeaturePlayer _featurePlayer;

	private Tween _tween;

	public Action OnUpdate;

	public void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void ShowWheelOfFortune()
	{
	}

	private void OnPlayerRankChangedHandler(int rank)
	{
	}

	private Tween CreateTween()
	{
		return null;
	}
}
