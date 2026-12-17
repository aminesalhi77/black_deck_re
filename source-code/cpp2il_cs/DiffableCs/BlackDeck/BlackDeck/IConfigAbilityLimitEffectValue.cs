namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAbilityLimitEffectValue
{

	public IReadOnlyList<IAbilitiesTargetTags> LimitTargetTags
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAbilitiesTargetTags> get_LimitTargetTags() { }

}

