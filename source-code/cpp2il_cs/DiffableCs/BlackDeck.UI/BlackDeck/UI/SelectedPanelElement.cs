namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SelectedPanelElement : PoolElement
{
	[SerializeField]
	protected CardUI selectedCardUI; //Field offset: 0x50

	public CardUI CardUI
	{
		 get { } //Length: 8
	}

	public SelectedPanelElement() { }

	public CardUI get_CardUI() { }

	public virtual void ResetElement() { }

	public void Setup() { }

	public override void Setup(ICardBase card) { }

}

