namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal class CardDifference : CardDifference
{

	public CardDifference`1(CardPropertyType propertyType, T firstValue, T secondValue) { }

	public virtual T GetDifference() { }

	protected virtual int GetDifferenceSign() { }

	protected virtual string GetDifferenceString() { }

}

