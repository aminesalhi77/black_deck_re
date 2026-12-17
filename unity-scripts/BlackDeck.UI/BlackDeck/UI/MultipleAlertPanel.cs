using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class MultipleAlertPanel : AlertPanel
{
	[SerializeField]
	private List<AlertPanel> alertPanels;

	[SerializeField]
	private bool isActiveInHierarchy;

	public override IEnumerable<AlertType> AlertTypes => null;
}
