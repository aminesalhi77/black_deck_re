namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class AbilitiesWeightTags : IAbilitiesWeightTags
{
	[SerializeField]
	private int weight; //Field offset: 0x10
	[SerializeField]
	private List<String> tags; //Field offset: 0x18

	public override List<String> Tags
	{
		 get { } //Length: 8
	}

	public override int Weight
	{
		 get { } //Length: 8
	}

	public AbilitiesWeightTags() { }

	public override List<String> get_Tags() { }

	public override int get_Weight() { }

}

