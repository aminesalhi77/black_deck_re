namespace BlackDeck;

[NullableContext(1)]
public interface IBattleCardEffectUIData
{

	public IBattleCardEffect BattleCardEffect
	{
		 get { } //Length: 0
	}

	public Color Color
	{
		 get { } //Length: 0
	}

	public IConfigSetEquipment ConfigSetEquipment
	{
		 get { } //Length: 0
	}

	public int CurrentDuration
	{
		 get { } //Length: 0
	}

	public int Duration
	{
		 get { } //Length: 0
	}

	public AbilityEffectQualityType EffectQuality
	{
		 get { } //Length: 0
	}

	public bool IsFoilEffect
	{
		 get { } //Length: 0
	}

	public AbilityType SuppressedType
	{
		 get { } //Length: 0
	}

	public IBattleCardEffect get_BattleCardEffect() { }

	public Color get_Color() { }

	public IConfigSetEquipment get_ConfigSetEquipment() { }

	public int get_CurrentDuration() { }

	public int get_Duration() { }

	public AbilityEffectQualityType get_EffectQuality() { }

	public bool get_IsFoilEffect() { }

	public AbilityType get_SuppressedType() { }

	public string GetCardIconName() { }

	public string GetEffectIcon() { }

	public string GetLabel() { }

	public bool IsShowCard() { }

	public bool IsSquare() { }

}

