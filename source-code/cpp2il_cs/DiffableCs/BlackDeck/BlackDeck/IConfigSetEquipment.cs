namespace BlackDeck;

[NullableContext(1)]
public interface IConfigSetEquipment
{

	public IReadOnlyList<IConfigAbilityBase> Abilities
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigSetEquipmentAutoEquipTag> AutoEquipTags
	{
		 get { } //Length: 0
	}

	public float AutoEquipWeight
	{
		 get { } //Length: 0
	}

	public int CountToBonus
	{
		 get { } //Length: 0
	}

	public string DescriptionLocKey
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigEquipmentEffect> Effects
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigEquipmentElement> EquipmentElement
	{
		 get { } //Length: 0
	}

	public FractionType Fraction
	{
		 get { } //Length: 0
	}

	public Color IconColor
	{
		 get { } //Length: 0
	}

	public string IconName
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public string NameLocKey
	{
		 get { } //Length: 0
	}

	public string TextIconName
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigAbilityBase> get_Abilities() { }

	public IReadOnlyList<IConfigSetEquipmentAutoEquipTag> get_AutoEquipTags() { }

	public float get_AutoEquipWeight() { }

	public int get_CountToBonus() { }

	public string get_DescriptionLocKey() { }

	public IReadOnlyList<IConfigEquipmentEffect> get_Effects() { }

	public IReadOnlyList<IConfigEquipmentElement> get_EquipmentElement() { }

	public FractionType get_Fraction() { }

	public Color get_IconColor() { }

	public string get_IconName() { }

	public string get_Id() { }

	public string get_NameLocKey() { }

	public string get_TextIconName() { }

	public IConfigEquipmentElement GetEquipmentElementConfig(EquipmentSlot slot) { }

}

