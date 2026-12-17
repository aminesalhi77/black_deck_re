using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarAmountPanel : BaseElement
{
	[SerializeField]
	private Image icon;

	[SerializeField]
	private TMP_Text text;

	[Space]
	[SerializeField]
	private string infoLocalizeKeyLabel;

	[SerializeField]
	private string infoLocalizeKeyBody;

	public string Text
	{
		set
		{
		}
	}

	public Sprite Icon
	{
		set
		{
		}
	}

	public bool IsActive
	{
		set
		{
		}
	}

	public void PanelTap()
	{
	}
}
