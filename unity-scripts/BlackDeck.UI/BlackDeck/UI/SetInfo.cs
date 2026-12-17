using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SetInfo : PoolElement
{
	[SerializeField]
	private DownloadImage iconImage;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private CanvasGroup lineState;

	[SerializeField]
	private string descriptionFormatKey;

	public TMP_Text DescriptionText => null;

	public void Setup(IConfigSetEquipment configSetEquipment)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetLineState(bool on)
	{
	}
}
