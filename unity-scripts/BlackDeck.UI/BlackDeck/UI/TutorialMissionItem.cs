using UnityEngine;

namespace BlackDeck.UI;

public class TutorialMissionItem : TutorialItem
{
	[SerializeField]
	[Space]
	private MissionPanel mission;

	public override string Id => null;
}
