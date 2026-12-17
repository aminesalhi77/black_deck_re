namespace BlackDeck.Config;

public class ConfigGodsSummonWeight : IConfigGodsSummonWeight, ISerializationCallbackReceiver
{
	[SerializeField]
	internal int amount; //Field offset: 0x10
	[SerializeField]
	internal int weight; //Field offset: 0x14
	private ObscuredInt _obscuredAmount; //Field offset: 0x18
	private ObscuredInt _obscuredWeight; //Field offset: 0x2C

	public override int Amount
	{
		 get { } //Length: 48
	}

	public override int Weight
	{
		 get { } //Length: 48
	}

	public ConfigGodsSummonWeight() { }

	public override int get_Amount() { }

	public override int get_Weight() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

