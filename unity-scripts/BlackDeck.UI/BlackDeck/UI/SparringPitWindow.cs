using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class SparringPitWindow : BaseWindow, ITopPanelWindow
{
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private Transform slotsRoot;

	[SerializeField]
	private RectTransform infoButtonRect;

	private IFeatureSparringPit _featureSparringPit;

	private readonly List<SparringPitSlot> _slots;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnVisible()
	{
	}

	public void OnInfoTap()
	{
	}

	private void OnResourceChanged(IEventBase eventBase)
	{
	}

	private void Refresh()
	{
	}
}
