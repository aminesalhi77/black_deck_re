using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SetPanel : BaseElement
{
	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private DownloadImage icon;

	public void Setup(IConfigSetEquipment configSetEquipment, bool isShowCount = false)
	{
	}
}
