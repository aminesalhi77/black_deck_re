using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class TutorialItemFake : TutorialItem
{
	[SerializeField]
	[Space]
	private List<GameObject> enableTutorialElements;

	public override void Activate(IConfigTutorialItem item, bool canInteract, int order)
	{
	}

	public override void Deactivate()
	{
	}
}
