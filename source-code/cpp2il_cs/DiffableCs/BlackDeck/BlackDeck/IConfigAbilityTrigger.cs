namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAbilityTrigger
{

	public IReadOnlyList<IAbilitiesWeightTags> WeightTags
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAbilitiesWeightTags> get_WeightTags() { }

}

