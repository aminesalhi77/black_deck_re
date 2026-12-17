namespace BlackDeck.Config;

public class EquipmentPrimaryStatConfig : EquipmentSecondaryStatConfig, IConfigEquipmentPrimaryStat, IConfigEquipmentSecondaryStat, IEquipmentSlotConfig
{
	[SerializeField]
	private int level; //Field offset: 0x24

	public override int Level
	{
		 get { } //Length: 8
	}

	public EquipmentPrimaryStatConfig(int level, int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, float value) { }

	public override int get_Level() { }

}

