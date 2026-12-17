using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class ChainOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private new Action m_OnCloseOffer;

	[SerializeField]
	private OfferPanel offerPanel;

	[SerializeField]
	private GameObject timerState;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private Transform progressButtonsRoot;

	private readonly List<IDataOfferActive> _offers;

	private readonly List<ProgressButton> _progressButtons;

	private IEventTime _eventTime;

	private int _activeIndex;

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

	private void UpdateTimer()
	{
	}

	private void OnProgressButtonTap(ProgressButton progressButton)
	{
	}

	private void SelectOfferIndex(int index)
	{
	}
}
