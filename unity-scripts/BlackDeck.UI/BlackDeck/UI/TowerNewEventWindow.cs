using UnityEngine;

namespace BlackDeck.UI;

public class TowerNewEventWindow : BaseWindow
{
	[SerializeField]
	private DownloadImage backgroundImage;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnClosedClicked()
	{
	}

	public void OnEnterClicked()
	{
	}
}
