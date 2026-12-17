using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class TabsPanel : BaseElement
{
	[Serializable]
	public class Tab
	{
		public SwapStateButton tabButton;

		public GameObject contentState;
	}

	[CompilerGenerated]
	private Action<TabInfo> m_OnTabSelected;

	[SerializeField]
	protected Tab[] tabs;

	protected int _currentTabIndex;

	public IReadOnlyList<Tab> Tabs => null;

	public int CurrentTabIndex => 0;

	public event Action<TabInfo> OnTabSelected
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

	public virtual void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTabTap(int index)
	{
	}

	public virtual void SelectTab(TabInfo tabInfo, bool suppressEventIfSameTab = true)
	{
	}
}
