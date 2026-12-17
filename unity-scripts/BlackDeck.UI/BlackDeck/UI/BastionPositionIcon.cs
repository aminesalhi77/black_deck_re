using UnityEngine;

namespace BlackDeck.UI;

public class BastionPositionIcon : BaseElement
{
	[SerializeField]
	private BastionPositionIconColor blue;

	[SerializeField]
	private BastionPositionIconColor red;

	[SerializeField]
	private GameObject blueState;

	[SerializeField]
	private GameObject redState;

	public void Setup(ConfigEnums.GuildWarPosition position, bool isAttack)
	{
	}
}
