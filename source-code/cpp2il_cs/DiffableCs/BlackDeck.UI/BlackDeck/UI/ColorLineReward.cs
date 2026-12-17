namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ColorLineReward : BaseElement
{
	[SerializeField]
	private RectTransform root; //Field offset: 0x30
	private readonly List<OfferItem> _rewards; //Field offset: 0x38

	public ColorLineReward() { }

	public virtual void ResetElement() { }

	public void Setup(IReadOnlyList<IDataModelItem> rewards, int startIndex, int count) { }

}

