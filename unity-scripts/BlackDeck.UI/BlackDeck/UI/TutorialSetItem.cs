using UnityEngine;

namespace BlackDeck.UI;

public class TutorialSetItem : TutorialItem
{
	[Space]
	[SerializeField]
	private SetTitle setTitle;

	public override string Id => null;
}
