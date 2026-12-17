using System;
using System.Collections.Generic;
using Coffee.UIEffects;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class MainMenuWindowAnim : MonoBehaviour
{
	[SerializeField]
	private GameObject bird;

	[SerializeField]
	private int maxBirdCount;

	[Space]
	[SerializeField]
	private RectTransform cache;

	[SerializeField]
	private RectTransform birdPos1;

	[SerializeField]
	private RectTransform birdPos2;

	[Space]
	[SerializeField]
	private RectTransform campaignTransform;

	[Space]
	[SerializeField]
	private UIDissolve logo;

	[SerializeField]
	private Graphic logoBackground;

	[SerializeField]
	[Space]
	private CanvasGroup mainCanvasGroup;

	[SerializeField]
	private CanvasGroup buttonsCanvasGroup;

	[SerializeField]
	private CanvasGroup buttonCampaignCanvasGroup;

	private Tween _campaignTween;

	private float _loadTimeScale;

	private readonly List<Tween> _loadAnimations;

	private readonly List<Tween> _birdTweens;

	private readonly List<GameObject> _birds;

	private readonly List<GameObject> _birdsCache;

	private float _timer;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SkipLoadAnimation()
	{
	}

	public void LoadAnimation(Action onComplete)
	{
	}

	private void AddAnimation(Tween anim)
	{
	}

	private void StopAnimations()
	{
	}

	public void ResetElement()
	{
	}
}
