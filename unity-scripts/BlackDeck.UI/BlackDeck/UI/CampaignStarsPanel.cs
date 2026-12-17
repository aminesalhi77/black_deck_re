using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CampaignStarsPanel : BaseElement
{
	[Space]
	[SerializeField]
	private List<RectTransform> stars;

	[SerializeField]
	private List<ParticlePlay> starsFX;

	[Space]
	[SerializeField]
	private CanvasGroup animationCanvasGroup;

	[SerializeField]
	private CanvasGroup cardCanvasGroup;

	[Space]
	[SerializeField]
	private RectTransform cardRect;

	[Space]
	[SerializeField]
	private TMP_Text countCardText;

	private readonly List<bool> _states;

	private readonly List<Tween> _animations;

	private float _timeScale;

	private int _starID;

	public void PlayAnimation(int countCard, int forTwoStar, int forThreeStar, Action onComplete = null)
	{
	}

	private void ShowStar(int starID, Action onComplete = null)
	{
	}

	public new void ResetElement()
	{
	}

	private void AddAnimation(Tween anim)
	{
	}

	private void StopAnimations()
	{
	}

	public void SkipAnimation()
	{
	}

	private void ResetTimeScale()
	{
	}
}
