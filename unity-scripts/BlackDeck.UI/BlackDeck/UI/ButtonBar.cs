using UnityEngine;

namespace BlackDeck.UI;

public class ButtonBar : BaseElement
{
	[SerializeField]
	private SwapStateButton button;

	[SerializeField]
	private GameObject normalCardsState;

	[SerializeField]
	private GameObject normalGodsState;

	[SerializeField]
	private GameObject activeCardsState;

	[SerializeField]
	private GameObject activeGodsState;

	public SwapStateButton Button => null;

	public void Setup(bool isGods)
	{
	}
}
