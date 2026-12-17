namespace BlackDeck.Features;

public class FeatureSettings : FeatureBase, IFeatureSettings, IFeature
{
	[CompilerGenerated]
	[Nullable(1)]
	private Action OnFastSacrificeSettingsChanged; //Field offset: 0x10
	private int _battleSpeed; //Field offset: 0x18
	private int _autoBattleSpeed; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <IsBattleAutoplayEnable>k__BackingField; //Field offset: 0x20

	[Nullable(1)]
	public override event Action OnFastSacrificeSettingsChanged
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 add { } //Length: 156
		[CompilerGenerated]
		[NullableContext(1)]
		 remove { } //Length: 156
	}

	public override int AutoBattleSpeed
	{
		 get { } //Length: 20
		 set { } //Length: 8
	}

	public override int BattleSpeed
	{
		 get { } //Length: 16
		 set { } //Length: 8
	}

	public override bool DontShowPossibleUseCardInFuse
	{
		 get { } //Length: 296
		 set { } //Length: 636
	}

	public override bool DontShowSacrificeCard3Stars
	{
		 get { } //Length: 292
		 set { } //Length: 632
	}

	public override bool DontShowSacrificeCardSkins
	{
		 get { } //Length: 296
		 set { } //Length: 636
	}

	public override bool DontShowSacrificeCardTrait
	{
		 get { } //Length: 296
		 set { } //Length: 636
	}

	public override bool DontShowSacrificeCardWithEquipments
	{
		 get { } //Length: 296
		 set { } //Length: 636
	}

	public override bool DontShowSacrificeCardWithFoil
	{
		 get { } //Length: 296
		 set { } //Length: 636
	}

	public override int EquipmentUpgradeOption
	{
		 get { } //Length: 296
		 set { } //Length: 628
	}

	public override bool IsBattleAutoplayEnable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override bool IsPriorityFastSacrificeBrews
	{
		 get { } //Length: 296
		 set { } //Length: 736
	}

	public override bool IsUsingFastSacrificeEpicCards
	{
		 get { } //Length: 296
		 set { } //Length: 736
	}

	public override bool IsUsingFastSacrificeRareCards
	{
		 get { } //Length: 296
		 set { } //Length: 736
	}

	public FeatureSettings() { }

	[CompilerGenerated]
	[NullableContext(1)]
	private void <set_IsPriorityFastSacrificeBrews>b__35_0(DataRequestSetIsPriorityFastSacrificeBrews _) { }

	[CompilerGenerated]
	[NullableContext(1)]
	private void <set_IsUsingFastSacrificeEpicCards>b__32_0(DataRequestSetIsUsingFastSacrificeEpicCards _) { }

	[CompilerGenerated]
	[NullableContext(1)]
	private void <set_IsUsingFastSacrificeRareCards>b__29_0(DataRequestSetIsUsingFastSacrificeRareCards _) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override void add_OnFastSacrificeSettingsChanged(Action value) { }

	public override int get_AutoBattleSpeed() { }

	public override int get_BattleSpeed() { }

	public override bool get_DontShowPossibleUseCardInFuse() { }

	public override bool get_DontShowSacrificeCard3Stars() { }

	public override bool get_DontShowSacrificeCardSkins() { }

	public override bool get_DontShowSacrificeCardTrait() { }

	public override bool get_DontShowSacrificeCardWithEquipments() { }

	public override bool get_DontShowSacrificeCardWithFoil() { }

	public override int get_EquipmentUpgradeOption() { }

	[CompilerGenerated]
	public override bool get_IsBattleAutoplayEnable() { }

	public override bool get_IsPriorityFastSacrificeBrews() { }

	public override bool get_IsUsingFastSacrificeEpicCards() { }

	public override bool get_IsUsingFastSacrificeRareCards() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override void remove_OnFastSacrificeSettingsChanged(Action value) { }

	public override void set_AutoBattleSpeed(int value) { }

	public override void set_BattleSpeed(int value) { }

	public override void set_DontShowPossibleUseCardInFuse(bool value) { }

	public override void set_DontShowSacrificeCard3Stars(bool value) { }

	public override void set_DontShowSacrificeCardSkins(bool value) { }

	public override void set_DontShowSacrificeCardTrait(bool value) { }

	public override void set_DontShowSacrificeCardWithEquipments(bool value) { }

	public override void set_DontShowSacrificeCardWithFoil(bool value) { }

	public override void set_EquipmentUpgradeOption(int value) { }

	[CompilerGenerated]
	public override void set_IsBattleAutoplayEnable(bool value) { }

	public override void set_IsPriorityFastSacrificeBrews(bool value) { }

	public override void set_IsUsingFastSacrificeEpicCards(bool value) { }

	public override void set_IsUsingFastSacrificeRareCards(bool value) { }

}

