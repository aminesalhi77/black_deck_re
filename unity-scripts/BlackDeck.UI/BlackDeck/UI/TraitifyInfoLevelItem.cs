using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TraitifyInfoLevelItem : PoolElement
{
	[SerializeField]
	private TraitIcon levelOpenPanel;

	[SerializeField]
	private TraitIcon levelClosePanel;

	[SerializeField]
	[Space]
	private TraitSkillIcon skillOpenPanel;

	[SerializeField]
	private TraitSkillIcon skillClosePanel;

	[Space]
	[SerializeField]
	private TMP_Text strenghtStatText;

	[SerializeField]
	private TMP_Text antiCritChanceStatText;

	[SerializeField]
	private TMP_Text antiCritDamageStatText;

	[Space]
	[SerializeField]
	private GameObject highlightPanel;

	[Space]
	[SerializeField]
	private Image lockStateImage;

	[Space]
	[SerializeField]
	private Image topLineImage;

	public void Setup(TraitifyInfoPopUpDynamicController controller)
	{
	}

	public override void ResetElement()
	{
	}
}
