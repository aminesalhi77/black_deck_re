using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TowerFloorLine : PoolElement
{
	[SerializeField]
	private RectTransform mainRect;

	[SerializeField]
	private LayoutElement layoutElement;

	[Space]
	[SerializeField]
	private List<GameObject> buttonStates;

	[SerializeField]
	private TMP_Text floorNumber;

	[SerializeField]
	[Space]
	private RectTransform dotsRoot;

	[Space]
	[SerializeField]
	private GameObject startPos;

	[SerializeField]
	[Space]
	private GameItem reward;

	[SerializeField]
	private GameObject doneIcon;

	[SerializeField]
	[Space]
	private TowerTimer timer;

	[Space]
	[SerializeField]
	private RectTransform currentButtonRect;

	[SerializeField]
	private Image currentButtonLight;

	[Space]
	[SerializeField]
	private AdBubbleTimerReduce adRewardBubble;

	private const int DotCount = 15;

	private readonly List<TowerDot> _towerDots;

	private int _towerFloor;

	private IFeatureTower _featureTower;

	private IFeatureAdRewards _featureAdRewards;

	private Tween _currentButtonScaleTween;

	private Tween _currentButtonLightTween;

	private UniTask _adTowerStaminaTask;

	public void SetAnchor(Vector2 value)
	{
	}

	public void Setup(int floorNum, IFeatureTower featureTower, bool fake = false)
	{
	}

	public override void ResetElement()
	{
	}

	private void DataEventResourceChangedHandler(IEventBase eventBase)
	{
	}

	private void SetupDots(TowerButtonState state, int dotCount, bool fake = false)
	{
	}

	private void UpdateReward(TowerButtonState state)
	{
	}

	private void UpdateTimer(TowerButtonState state)
	{
	}

	private void PlayCurrentAnimation()
	{
	}

	private void StopCurrentAnimation()
	{
	}

	public void OnAdRewardClicked()
	{
	}

	public void OnRewardClicked(RectTransform rectTransform)
	{
	}

	public void OnLevelClicked()
	{
	}

	private TowerButtonState GetState()
	{
		return TowerButtonState.Locked;
	}

	private void ClearDots()
	{
	}

	private void OnRefreshTimerHandler(TimeSpan value)
	{
	}

	public override void OnReturnToPool()
	{
	}
}
