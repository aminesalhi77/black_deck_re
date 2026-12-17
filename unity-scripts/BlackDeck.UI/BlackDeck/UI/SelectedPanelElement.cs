using UnityEngine;

namespace BlackDeck.UI;

public class SelectedPanelElement : PoolElement
{
	[SerializeField]
	protected CardUI selectedCardUI;

	public CardUI CardUI => null;

	public void Setup()
	{
	}

	public virtual void Setup(ICardBase card)
	{
	}

	public override void ResetElement()
	{
	}
}
