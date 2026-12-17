using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SkillUpgradeSlot : SkillSlot
{
	[SerializeField]
	[Space]
	private TMP_Text oldLevelLabel;

	[SerializeField]
	private TMP_Text newLevelLabel;

	[SerializeField]
	private GameObject upgrageState;

	[SerializeField]
	private GameObject arrowState;

	[SerializeField]
	private GameObject upgrageTextState;

	private IAbilitiesObjects _skillData;

	public void Setup(IDeckCard deckCard, IReadOnlyList<IAbilitiesObjects> skills, ConfigEnums.AbilitySlot slotType, int oldLevel, int newLevel)
	{
	}
}
