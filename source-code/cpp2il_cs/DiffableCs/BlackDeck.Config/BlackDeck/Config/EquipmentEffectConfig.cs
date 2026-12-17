namespace BlackDeck.Config;

public class EquipmentEffectConfig : IConfigEquipmentEffect
{
	[SerializeField]
	private EquipmentAttributeType _type; //Field offset: 0x10
	[SerializeField]
	private int _value; //Field offset: 0x14

	public override EquipmentAttributeType Type
	{
		 get { } //Length: 8
	}

	public override int Value
	{
		 get { } //Length: 8
	}

	public EquipmentEffectConfig() { }

	public override EquipmentAttributeType get_Type() { }

	public override int get_Value() { }

}

