namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigCompensationBase : IConfigCompensationBase
{
	[SerializeField]
	private List<MailLootConfig> loot; //Field offset: 0x10
	[SerializeField]
	private float ltv; //Field offset: 0x18

	public override IReadOnlyList<IDataLootConfig> Loot
	{
		 get { } //Length: 8
	}

	public override float Ltv
	{
		 get { } //Length: 8
	}

	public ConfigCompensationBase() { }

	public override IReadOnlyList<IDataLootConfig> get_Loot() { }

	public override float get_Ltv() { }

}

