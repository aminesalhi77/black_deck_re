using UnityEngine;

namespace BlackDeck.UI;

public class AdButtonView : MonoBehaviour
{
	[SerializeField]
	private GameObject enableState;

	[SerializeField]
	private GameObject disableState;

	[SerializeField]
	private GameObject adIcon;

	[SerializeField]
	private GameObject adTicketIcon;

	public bool IsEnable => false;

	public void Setup(bool isEnable, bool isAdTicketAvailable)
	{
	}
}
