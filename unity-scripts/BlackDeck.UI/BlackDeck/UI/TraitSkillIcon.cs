using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TraitSkillIcon : BaseElement
{
	[SerializeField]
	private DownloadImage traitImage;

	[SerializeField]
	private TMP_Text traitText;

	public void Setup(string spriteName, int traitLevel)
	{
	}

	public override void ResetElement()
	{
	}
}
