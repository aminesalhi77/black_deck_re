namespace BlackDeck.Config;

public class ConfigCompensationSetBonus : ConfigCompensationBase, IConfigCompensationSetBonus, IConfigCompensationBase
{
	[Nullable(1)]
	[SerializeField]
	private string setId; //Field offset: 0x20

	[Nullable(1)]
	public override string SetId
	{
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public ConfigCompensationSetBonus() { }

	[NullableContext(1)]
	public override string get_SetId() { }

}

