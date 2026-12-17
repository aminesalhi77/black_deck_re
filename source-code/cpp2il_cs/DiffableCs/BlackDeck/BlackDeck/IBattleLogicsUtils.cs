namespace BlackDeck;

[NullableContext(1)]
public interface IBattleLogicsUtils
{

	public string DamagedTag
	{
		 get { } //Length: 0
	}

	public string DyingTag
	{
		 get { } //Length: 0
	}

	public string GuildBossEnrageEffectTag
	{
		 get { } //Length: 0
	}

	public string HealthyTag
	{
		 get { } //Length: 0
	}

	public string IgnoreBossShieldTag
	{
		 get { } //Length: 0
	}

	public int MinCriticalDamagePercent
	{
		 get { } //Length: 0
	}

	public string PreserveOnReincarnateTag
	{
		 get { } //Length: 0
	}

	public string ReincarnatingTag
	{
		 get { } //Length: 0
	}

	public string SkipBossShieldCheckTag
	{
		 get { } //Length: 0
	}

	public string SkipStealthCheckTag
	{
		 get { } //Length: 0
	}

	public string SummonedTag
	{
		 get { } //Length: 0
	}

	public string SummonForAllyTag
	{
		 get { } //Length: 0
	}

	public string SummonForEnemyTag
	{
		 get { } //Length: 0
	}

	public string TransformedTag
	{
		 get { } //Length: 0
	}

	public string get_DamagedTag() { }

	public string get_DyingTag() { }

	public string get_GuildBossEnrageEffectTag() { }

	public string get_HealthyTag() { }

	public string get_IgnoreBossShieldTag() { }

	public int get_MinCriticalDamagePercent() { }

	public string get_PreserveOnReincarnateTag() { }

	public string get_ReincarnatingTag() { }

	public string get_SkipBossShieldCheckTag() { }

	public string get_SkipStealthCheckTag() { }

	public string get_SummonedTag() { }

	public string get_SummonForAllyTag() { }

	public string get_SummonForEnemyTag() { }

	public string get_TransformedTag() { }

	[NullableContext(0)]
	public ValueTuple<AttackPattern, Int32> GetAttackPatternAndTargetCount(IBattleCard attackCard) { }

	public bool IsMatchesTag(List<String> where, string targetTag) { }

	public bool IsMatchesTags(List<String> where, IReadOnlyList<IAbilitiesTargetTags> targetTags) { }

	public bool IsNeedCombineEffect(AbilityType type) { }

	public bool IsNeedDeliveryEffect(AbilityType type) { }

	public bool IsNeedRetaliate(IBattleCard attackCard, IBattleCard targetCard) { }

}

