using UnityEngine;

namespace BlackDeck.UI;

public class TutorialSkillSlot : TutorialItem
{
	[SerializeField]
	[Space]
	protected SkillSlot skillSlot;

	public override string Id => null;
}
