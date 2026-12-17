namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureSettings : IFeature
{

	public event Action OnFastSacrificeSettingsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public int AutoBattleSpeed
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int BattleSpeed
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool DontShowPossibleUseCardInFuse
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool DontShowSacrificeCard3Stars
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool DontShowSacrificeCardSkins
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool DontShowSacrificeCardTrait
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool DontShowSacrificeCardWithEquipments
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool DontShowSacrificeCardWithFoil
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int EquipmentUpgradeOption
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsBattleAutoplayEnable
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsPriorityFastSacrificeBrews
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsUsingFastSacrificeEpicCards
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsUsingFastSacrificeRareCards
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnFastSacrificeSettingsChanged(Action value) { }

	public int get_AutoBattleSpeed() { }

	public int get_BattleSpeed() { }

	public bool get_DontShowPossibleUseCardInFuse() { }

	public bool get_DontShowSacrificeCard3Stars() { }

	public bool get_DontShowSacrificeCardSkins() { }

	public bool get_DontShowSacrificeCardTrait() { }

	public bool get_DontShowSacrificeCardWithEquipments() { }

	public bool get_DontShowSacrificeCardWithFoil() { }

	public int get_EquipmentUpgradeOption() { }

	public bool get_IsBattleAutoplayEnable() { }

	public bool get_IsPriorityFastSacrificeBrews() { }

	public bool get_IsUsingFastSacrificeEpicCards() { }

	public bool get_IsUsingFastSacrificeRareCards() { }

	[CompilerGenerated]
	public void remove_OnFastSacrificeSettingsChanged(Action value) { }

	public void set_AutoBattleSpeed(int value) { }

	public void set_BattleSpeed(int value) { }

	public void set_DontShowPossibleUseCardInFuse(bool value) { }

	public void set_DontShowSacrificeCard3Stars(bool value) { }

	public void set_DontShowSacrificeCardSkins(bool value) { }

	public void set_DontShowSacrificeCardTrait(bool value) { }

	public void set_DontShowSacrificeCardWithEquipments(bool value) { }

	public void set_DontShowSacrificeCardWithFoil(bool value) { }

	public void set_EquipmentUpgradeOption(int value) { }

	public void set_IsBattleAutoplayEnable(bool value) { }

	public void set_IsPriorityFastSacrificeBrews(bool value) { }

	public void set_IsUsingFastSacrificeEpicCards(bool value) { }

	public void set_IsUsingFastSacrificeRareCards(bool value) { }

}

