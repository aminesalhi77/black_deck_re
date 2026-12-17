using System;
using UnityEngine;

namespace BlackDeck.UI;

public class CardSkinsFilterPopUp : BaseWindowWithData<CardSkinsFilterWindowData>
{
	[SerializeField]
	private TabsPanel typeTabsPanel;

	[SerializeField]
	private TabsPanel factionTabsPanel;

	[SerializeField]
	private TribesTabsPanel tribeTabsPanel;

	[SerializeField]
	private TabsPanel rarityTabsPanel;

	[SerializeField]
	private SwapStateButton resetButton;

	[SerializeField]
	private EffectScroll scroll;

	private Action<int, int, int, int> _callback;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnResetTap()
	{
	}

	public void OnApplyTap()
	{
	}

	private void OnTabSelected(TabInfo _)
	{
	}

	private void UpdateResetButton()
	{
	}
}
