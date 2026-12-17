using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardClassSkillPanel : BaseElement
{
	[SerializeField]
	private DownloadImage skillIcon;

	[SerializeField]
	private TMP_Text labelText;

	public void Setup(string spriteName, string label)
	{
	}

	public override void ResetElement()
	{
	}
}
