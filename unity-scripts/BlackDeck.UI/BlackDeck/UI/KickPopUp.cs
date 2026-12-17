using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class KickPopUp : DemotePopUp
{
	[SerializeField]
	private Toggle clearMessagesToggle;

	[SerializeField]
	private GameObject championState;

	protected override void OnOpen()
	{
	}

	public void OnClearMessagesClick()
	{
	}
}
