using UnityEngine;

namespace BlackDeck.UI;

public class TutorialCardItem : TutorialItem
{
	[Space]
	[SerializeField]
	protected MonoBehaviour battleCardUI;

	public override string Id => null;
}
