using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public abstract class LiveOpsBasePanel : PoolElement
{
	[CompilerGenerated]
	private Action m_OnClosed;

	[CompilerGenerated]
	private Action m_OnEventVisibilityChanged;

	[SerializeField]
	protected GameObject emptyEventsPanel;

	[SerializeField]
	[Space]
	protected ShopButton shopButton;

	[SerializeField]
	[Space]
	protected ScrollRect scrollRect;

	protected List<LiveOpsItemPanel> _panels;

	protected IConfigLiveOpsEvent? _shopEventConfig;

	protected List<LiveOpsItemPanel> _startedUnlockedPanels;

	protected List<LiveOpsItemPanel> _startedLockedPanels;

	protected List<LiveOpsItemPanel> _announcedPanels;

	protected List<LiveOpsItemPanel> _finishedPanels;

	protected IFeatureLiveOps _featureLiveOps;

	public event Action OnClosed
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

	public event Action OnEventVisibilityChanged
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

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void OnShopClicked()
	{
	}

	public void OnBackClicked()
	{
	}

	public virtual void SetupEvents(IConfigLiveOpsGroup eventGroup)
	{
	}

	public virtual bool CanBeClosed()
	{
		return false;
	}

	public virtual void UpdateEvent(string id)
	{
	}

	protected void SetupEventPanel(string id, ConfigEnums.LiveOpsEventType eventType, LiveOpsStatus eventStatus)
	{
	}

	protected void SetupShop(string id, LiveOpsStatus status)
	{
	}

	protected void SortPanels()
	{
	}

	protected void RemoveLiveOpsItemPanel(LiveOpsItemPanel panel)
	{
	}

	protected void InvokeVisibilityChangedEvent()
	{
	}

	private void SetPanelsSibling(List<LiveOpsItemPanel> panels)
	{
	}

	private void ClearPanels()
	{
	}
}
