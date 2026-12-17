using UnityEngine;

namespace BlackDeck.UI;

public class ShopButton : BaseElement
{
	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private AlertPanel alertPanel;

	public void Setup(IConfigShop configShop)
	{
	}

	public override void ResetElement()
	{
	}
}
