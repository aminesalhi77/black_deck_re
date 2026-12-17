namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigGodsSummonDropType : IConfigGodsSummonDropType
{
	[FromCsv("$Type")]
	[SerializeField]
	internal CardTypes type; //Field offset: 0x10
	[FromCsv("TopX")]
	[SerializeField]
	internal int topX; //Field offset: 0x14
	[FromCsv("DropWeight")]
	[SerializeField]
	internal int dropWeight; //Field offset: 0x18
	[SerializeField]
	internal List<ConfigGodsSummonWeight> weights; //Field offset: 0x20

	public override int DropWeight
	{
		 get { } //Length: 8
	}

	public override int TopX
	{
		 get { } //Length: 8
	}

	public override CardTypes Type
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigGodsSummonWeight> Weights
	{
		 get { } //Length: 8
	}

	public ConfigGodsSummonDropType() { }

	public override int get_DropWeight() { }

	public override int get_TopX() { }

	public override CardTypes get_Type() { }

	public override IReadOnlyList<IConfigGodsSummonWeight> get_Weights() { }

}

