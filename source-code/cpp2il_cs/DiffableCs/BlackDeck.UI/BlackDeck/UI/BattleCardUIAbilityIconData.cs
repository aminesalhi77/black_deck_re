namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class BattleCardUIAbilityIconData : IBattleCardUIAbilityIconData
{
	[CompilerGenerated]
	private readonly string <IconName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private BattleCardEffectBoostType <BoostType>k__BackingField; //Field offset: 0x18

	public private override BattleCardEffectBoostType BoostType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override string IconName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCardUIAbilityIconData(string iconName, BattleCardEffectBoostType boostType) { }

	[CompilerGenerated]
	public override BattleCardEffectBoostType get_BoostType() { }

	[CompilerGenerated]
	public override string get_IconName() { }

	[CompilerGenerated]
	private void set_BoostType(BattleCardEffectBoostType value) { }

	public void UpdateBoostType(BattleCardEffectBoostType boostType) { }

}

