namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigGodsSummonItem : IConfigGodsSummonItem
{
	[SerializeField]
	internal string id; //Field offset: 0x10
	[FromCsv("DropWeight")]
	[SerializeField]
	internal int dropWeight; //Field offset: 0x18
	[SerializeField]
	internal List<ConfigGodsSummonWeight> weights; //Field offset: 0x20

	public override int DropWeight
	{
		 get { } //Length: 8
	}

	public override string Id
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigGodsSummonWeight> Weights
	{
		 get { } //Length: 8
	}

	public ConfigGodsSummonItem() { }

	public override int get_DropWeight() { }

	public override string get_Id() { }

	public override IReadOnlyList<IConfigGodsSummonWeight> get_Weights() { }

}

