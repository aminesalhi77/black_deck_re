using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class MapDotStageUI : PoolElement
{
	[SerializeField]
	[Space]
	private GameObject border;

	[SerializeField]
	private Image dungeonBorderImage;

	[SerializeField]
	private DownloadImage mainImage;

	[SerializeField]
	[Space]
	private Image campaignShadowImage;

	[SerializeField]
	private Image dungeonShadowImage;

	[SerializeField]
	[Space]
	private Image barImage;

	[SerializeField]
	private DownloadImage barIcon;

	[SerializeField]
	private TMP_Text barText;

	[Space]
	[SerializeField]
	private GameObject stars;

	[SerializeField]
	private StarController starController;

	[Space]
	[SerializeField]
	private GameObject circleOn;

	[SerializeField]
	private GameObject circleOff;

	[SerializeField]
	private GameObject circleCurr;

	[SerializeField]
	private GameObject block;

	[SerializeField]
	[Space]
	private CanvasGroup fxCanvasGroup;

	[SerializeField]
	[Space]
	private GameObject timerLabel;

	[SerializeField]
	private TMP_Text timerLabelText;

	[SerializeField]
	private TimerBarUI timerBar;

	[Space]
	[SerializeField]
	private DefaultButton button;

	[Space]
	[SerializeField]
	private GameObject possibleLoot;

	[SerializeField]
	private SpriteAnimation possibleLootAnimation;

	[Space]
	[SerializeField]
	private Color darkGrey;

	[SerializeField]
	private Color lightGrey;

	[SerializeField]
	private Color yellow;

	[Space]
	[SerializeField]
	private Sprite greySprite;

	[SerializeField]
	[Space]
	private RectTransform arrowRect;

	[Space]
	[SerializeField]
	private ParticlePlay openFX;

	private bool _isActive;

	private Action _action;

	private Action _lockedAction;

	private Tween _arrowTween;

	public int Id { get; private set; }

	public void SetId(int id)
	{
	}

	public void OnButtonClick()
	{
	}

	public void PlayOpenFX(Action onComplete)
	{
	}

	public void SetTimer(bool state, string text)
	{
	}

	private void ResetTimer()
	{
	}

	public void SetImage(string imageMapID)
	{
	}

	public void SetImage(string imageMapID, string iconMapID, Color iconMapColor)
	{
	}

	public void SetActiveStage(bool isTargetStage)
	{
	}

	public void SetActiveDungeon(bool isActive)
	{
	}

	private void PlayArrow(bool state)
	{
	}

	public void SetLabel(string text)
	{
	}

	public void SetAction(Action action)
	{
	}

	public void SetLockedAction(Action action)
	{
	}

	public void SetStars(int starsCount)
	{
	}

	public void SetShadow(ConfigEnums.GameMode gameMode)
	{
	}

	public void SetPossibleLoot(IReadOnlyList<IDataModelItem> items)
	{
	}

	public void SetState(bool state)
	{
	}

	private void SetInactive()
	{
	}

	private void SetActive()
	{
	}

	public override void ResetElement()
	{
	}
}
