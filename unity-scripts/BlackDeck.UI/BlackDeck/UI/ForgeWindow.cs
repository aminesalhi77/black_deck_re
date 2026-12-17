using UnityEngine;

namespace BlackDeck.UI;

public class ForgeWindow : BaseWindow, ITopPanelWindow
{
	[Space]
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private FuseTabContent fuseTabContent;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void SetupFusion()
	{
	}
}
