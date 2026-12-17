using UnityEngine;

namespace BlackDeck.UI;

public class SellPopUp : BaseWindow, ISubWindow
{
	[SerializeField]
	private SellPanel sellPanel;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void Setup(SellPanel artifactsSellPanel)
	{
	}

	protected override void ResetWindow()
	{
	}

	private void OnSell(SellPanel obj)
	{
	}

	private void OnCancel(SellPanel obj)
	{
	}
}
