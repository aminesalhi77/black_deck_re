namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class SetMultiplierConfig
{
	[FromCsv("Set")]
	[SerializeField]
	private string setId; //Field offset: 0x10
	[FromCsv("Set multiplier")]
	[SerializeField]
	private float multiplier; //Field offset: 0x18

	public float Multiplier
	{
		 get { } //Length: 8
	}

	public string SetId
	{
		 get { } //Length: 8
	}

	public SetMultiplierConfig() { }

	public float get_Multiplier() { }

	public string get_SetId() { }

}

