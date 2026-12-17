namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelEquipment
{

	public IReadOnlyList<IDataModelEquipmentAttribute> Attributes
	{
		 get { } //Length: 0
	}

	public IConfigEquipmentElement EquipmentElementConfig
	{
		 get { } //Length: 0
	}

	public EquipmentSlot EquipmentSlot
	{
		 get { } //Length: 0
	}

	public EquipmentViewEnum EquipmentView
	{
		 get { } //Length: 0
	}

	public FractionType FractionType
	{
		 get { } //Length: 0
	}

	public string IconName
	{
		 get { } //Length: 0
	}

	public ulong Id
	{
		 get { } //Length: 0
	}

	public string IdAttributeConfig
	{
		 get { } //Length: 0
	}

	public bool IsOld
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public bool MultiSelectAttributes
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string NameKey
	{
		 get { } //Length: 0
	}

	public bool RandomSecondaryAttributes
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int Rank
	{
		 get { } //Length: 0
	}

	public EquipmentRarity Rarity
	{
		 get { } //Length: 0
	}

	public IConfigSetEquipment SetConfig
	{
		 get { } //Length: 0
	}

	public int SetCountToBonus
	{
		 get { } //Length: 0
	}

	public string SetDescriptionLocKey
	{
		 get { } //Length: 0
	}

	public string SetIcon
	{
		 get { } //Length: 0
	}

	public Color SetIconColor
	{
		 get { } //Length: 0
	}

	public string SetId
	{
		 get { } //Length: 0
	}

	public string SetNameLocKey
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelEquipmentAttribute> get_Attributes() { }

	public IConfigEquipmentElement get_EquipmentElementConfig() { }

	public EquipmentSlot get_EquipmentSlot() { }

	public EquipmentViewEnum get_EquipmentView() { }

	public FractionType get_FractionType() { }

	public string get_IconName() { }

	public ulong get_Id() { }

	public string get_IdAttributeConfig() { }

	public bool get_IsOld() { }

	public int get_Level() { }

	public bool get_MultiSelectAttributes() { }

	public string get_NameKey() { }

	public bool get_RandomSecondaryAttributes() { }

	public int get_Rank() { }

	public EquipmentRarity get_Rarity() { }

	public IConfigSetEquipment get_SetConfig() { }

	public int get_SetCountToBonus() { }

	public string get_SetDescriptionLocKey() { }

	public string get_SetIcon() { }

	public Color get_SetIconColor() { }

	public string get_SetId() { }

	public string get_SetNameLocKey() { }

	public float GetScore(IDeckCard card) { }

	public bool IsAttackTypes(out AttackTypes attackTypes) { }

	public bool IsFractionType(out FractionType fractionType) { }

	public bool IsSame(object obj) { }

	public void set_MultiSelectAttributes(bool value) { }

	public void set_RandomSecondaryAttributes(bool value) { }

}

