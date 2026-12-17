namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SetEquipmentConfig", menuName = "ScriptableObject/Equipment/SetEquipmentConfig", order = 101)]
[Nullable(0)]
[NullableContext(1)]
public class SetEquipmentConfig : BaseConfig, IConfigSetEquipment
{
	[Header("Info")]
	[SerializeField]
	private string id; //Field offset: 0x18
	[SerializeField]
	private string iconName; //Field offset: 0x20
	[SerializeField]
	private string textIconName; //Field offset: 0x28
	[SerializeField]
	private Color iconColor; //Field offset: 0x30
	[SerializeField]
	private FractionType fraction; //Field offset: 0x40
	[Header("Effects")]
	[SerializeField]
	private int countToBonus; //Field offset: 0x44
	[SerializeField]
	private List<EquipmentEffectConfig> effectConfigs; //Field offset: 0x48
	[SerializeField]
	private List<AbilityBaseObject> abilities; //Field offset: 0x50
	[Header("Equipments")]
	[SerializeField]
	private List<EquipmentElementConfig> equipmentElement; //Field offset: 0x58
	[Header("Auto equip")]
	[SerializeField]
	private float autoEquipWeight; //Field offset: 0x60
	[SerializeField]
	private List<SetEquipmentAutoEquipTag> autoEquipTags; //Field offset: 0x68

	private override IReadOnlyList<IConfigAbilityBase> BlackDeck.IConfigSetEquipment.Abilities
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IConfigSetEquipmentAutoEquipTag> BlackDeck.IConfigSetEquipment.AutoEquipTags
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigSetEquipment.AutoEquipWeight
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigSetEquipment.CountToBonus
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IConfigEquipmentEffect> BlackDeck.IConfigSetEquipment.Effects
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IConfigEquipmentElement> BlackDeck.IConfigSetEquipment.EquipmentElement
	{
		private get { } //Length: 8
	}

	private override FractionType BlackDeck.IConfigSetEquipment.Fraction
	{
		private get { } //Length: 8
	}

	private override Color BlackDeck.IConfigSetEquipment.IconColor
	{
		private get { } //Length: 12
	}

	private override string BlackDeck.IConfigSetEquipment.IconName
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigSetEquipment.TextIconName
	{
		private get { } //Length: 8
	}

	public override string DescriptionLocKey
	{
		 get { } //Length: 172
	}

	public override string Id
	{
		 get { } //Length: 8
	}

	public override string NameLocKey
	{
		 get { } //Length: 172
	}

	public SetEquipmentConfig() { }

	private override IReadOnlyList<IConfigAbilityBase> BlackDeck.IConfigSetEquipment.get_Abilities() { }

	private override IReadOnlyList<IConfigSetEquipmentAutoEquipTag> BlackDeck.IConfigSetEquipment.get_AutoEquipTags() { }

	private override float BlackDeck.IConfigSetEquipment.get_AutoEquipWeight() { }

	private override int BlackDeck.IConfigSetEquipment.get_CountToBonus() { }

	private override IReadOnlyList<IConfigEquipmentEffect> BlackDeck.IConfigSetEquipment.get_Effects() { }

	private override IReadOnlyList<IConfigEquipmentElement> BlackDeck.IConfigSetEquipment.get_EquipmentElement() { }

	private override FractionType BlackDeck.IConfigSetEquipment.get_Fraction() { }

	private override Color BlackDeck.IConfigSetEquipment.get_IconColor() { }

	private override string BlackDeck.IConfigSetEquipment.get_IconName() { }

	private override string BlackDeck.IConfigSetEquipment.get_TextIconName() { }

	public override string get_DescriptionLocKey() { }

	public override string get_Id() { }

	public override string get_NameLocKey() { }

	public override IConfigEquipmentElement GetEquipmentElementConfig(EquipmentSlot slot) { }

}

