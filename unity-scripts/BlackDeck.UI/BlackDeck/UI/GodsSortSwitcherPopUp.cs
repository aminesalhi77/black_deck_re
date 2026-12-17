using UnityEngine;

namespace BlackDeck.UI;

public class GodsSortSwitcherPopUp : BaseSwitcherPopUp<DataTypes.GodsSortType>
{
	[SerializeField]
	private GameObject strengthState;

	[SerializeField]
	private GameObject attackTypeState;

	[SerializeField]
	private GameObject healthState;

	public void Setup(bool isAltars)
	{
	}
}
