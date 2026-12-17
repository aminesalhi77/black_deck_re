namespace BlackDeck;

[NullableContext(1)]
public interface ICardAbilityComparisonResult
{

	public IReadOnlyList<ICardDifference> Differences
	{
		 get { } //Length: 0
	}

	public IConfigAbilityBase FirstAbility
	{
		 get { } //Length: 0
	}

	public IConfigAbilityBase SecondAbility
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ICardDifference> get_Differences() { }

	public IConfigAbilityBase get_FirstAbility() { }

	public IConfigAbilityBase get_SecondAbility() { }

	public ICardDifference GetDifference(CardPropertyType property) { }

	public bool HasDifference(CardPropertyType property) { }

}

