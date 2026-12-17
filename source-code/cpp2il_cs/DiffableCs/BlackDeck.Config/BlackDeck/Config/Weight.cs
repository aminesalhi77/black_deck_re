namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class Weight : IWeight
{
	[FormerlySerializedAs("_type")]
	[SerializeField]
	private string type; //Field offset: 0x10
	[FormerlySerializedAs("_value")]
	[SerializeField]
	private int weight; //Field offset: 0x18

	public override string Type
	{
		 get { } //Length: 8
	}

	public override int Value
	{
		 get { } //Length: 8
	}

	public Weight() { }

	public Weight(string type, int value) { }

	public override string get_Type() { }

	public override int get_Value() { }

}

