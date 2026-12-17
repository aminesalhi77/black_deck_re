using UnityEngine;

namespace BlackDeck.UI;

public class TutorialCardNameItem : TutorialItem
{
	[SerializeField]
	[Space]
	protected MonoBehaviour battleCardUI;

	public override string Id => null;
}
