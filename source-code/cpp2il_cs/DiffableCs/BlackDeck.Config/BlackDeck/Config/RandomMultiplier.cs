namespace BlackDeck.Config;

public class RandomMultiplier : IConfigRandomMultiplier
{
	[SerializeField]
	private EquipmentAttributeType attributeType; //Field offset: 0x10
	[FromCsv("Min")]
	[SerializeField]
	private float min; //Field offset: 0x14
	[FromCsv("Max")]
	[SerializeField]
	private float max; //Field offset: 0x18

	public override EquipmentAttributeType AttributeType
	{
		 get { } //Length: 8
	}

	public override float Max
	{
		 get { } //Length: 8
	}

	public override float Min
	{
		 get { } //Length: 8
	}

	public RandomMultiplier(EquipmentAttributeType attributeType) { }

	public override EquipmentAttributeType get_AttributeType() { }

	public override float get_Max() { }

	public override float get_Min() { }

}

