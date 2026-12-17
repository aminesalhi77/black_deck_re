namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class EquipmentElementConfig : IConfigEquipmentElement
{
	[SerializeField]
	private EquipmentSlot _slot; //Field offset: 0x10
	[SerializeField]
	private string _iconName; //Field offset: 0x18
	[SerializeField]
	private string _desctiptionLocKey; //Field offset: 0x20

	public override string IconName
	{
		 get { } //Length: 8
	}

	public override string NameKey
	{
		 get { } //Length: 8
	}

	public override EquipmentSlot Slot
	{
		 get { } //Length: 8
	}

	public EquipmentElementConfig() { }

	public override string get_IconName() { }

	public override string get_NameKey() { }

	public override EquipmentSlot get_Slot() { }

}

