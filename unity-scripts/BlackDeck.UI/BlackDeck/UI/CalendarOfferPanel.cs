using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class CalendarOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private new Action m_OnCloseOffer;

	[SerializeField]
	private OfferPanel offerPanel;

	[SerializeField]
	private GameObject disableState;

	[SerializeField]
	private GameObject timerState;

	[SerializeField]
	private GameObject alertState;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private RectTransform ribbonRect;

	[SerializeField]
	private float ribbon1RewardPositionY;

	[SerializeField]
	private float ribbonOtherRewardPositionY;

	private bool _isTimerState;

	private IFeatureTimer _featureTimer;

	public new event Action OnCloseOffer
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void ResetElement()
	{
	}

	public override float GetHeight()
	{
		return 0f;
	}

	public void OnCalendarTap()
	{
	}

	private void TimerUpdated()
	{
	}
}
