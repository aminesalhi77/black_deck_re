using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class XPBoostDisableInfoPopUp : InfoPopUp
{
	[SerializeField]
	private TextMeshProUGUI _descriptionText;

	[SerializeField]
	private DefaultButton _shopButton;

	protected override void OnOpen()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void ShopButtonClickHandler()
	{
	}
}
