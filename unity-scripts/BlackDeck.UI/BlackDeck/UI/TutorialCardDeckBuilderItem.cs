using UnityEngine;

namespace BlackDeck.UI;

public class TutorialCardDeckBuilderItem : TutorialItem
{
	[Space]
	[SerializeField]
	private CardUI card;

	public string OverrideId { get; set; }

	public override string Id => null;
}
