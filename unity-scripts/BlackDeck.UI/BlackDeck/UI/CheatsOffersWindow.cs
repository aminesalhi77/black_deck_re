using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CheatsOffersWindow : BaseWindow
{
	[SerializeField]
	private CheatAddOfferItemDynamicGrid grid;

	[SerializeField]
	private TMP_InputField inputField;

	[SerializeField]
	protected ScrollRect scroll;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void CloseButtonClick()
	{
	}

	public void OnRequest()
	{
	}

	public void OnEndEdit(string value)
	{
	}

	public void SetupOffers()
	{
	}

	private void Open()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void ClearOffers()
	{
	}
}
