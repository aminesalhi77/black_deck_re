namespace BlackDeck;

[NullableContext(1)]
public interface IConfigMain
{

	public int ActiveDaysHistoryLength
	{
		 get { } //Length: 0
	}

	public bool ActiveOnArena
	{
		 get { } //Length: 0
	}

	public bool ActiveOnLink
	{
		 get { } //Length: 0
	}

	public bool ActiveOnPay
	{
		 get { } //Length: 0
	}

	public int ArenaFreeRefreshBaseValue
	{
		 get { } //Length: 0
	}

	public int AutoplayAvailableStartChapter
	{
		 get { } //Length: 0
	}

	public int ChangeNamePrice
	{
		 get { } //Length: 0
	}

	public CardInfoPage CodexWindow
	{
		 get { } //Length: 0
	}

	public int DeckSyncDelay
	{
		 get { } //Length: 0
	}

	public float EvolutionRatio
	{
		 get { } //Length: 0
	}

	public int FortuneSpinRefreshBaseValue
	{
		 get { } //Length: 0
	}

	public CardInfoPage FragmentWindow
	{
		 get { } //Length: 0
	}

	public int FreeCommonChipRegenBaseValue
	{
		 get { } //Length: 0
	}

	public CardInfoPage GuildWindow
	{
		 get { } //Length: 0
	}

	public CardInfoPage LiveOpsRewardWindow
	{
		 get { } //Length: 0
	}

	public int MaxDungeonsAllEnergy
	{
		 get { } //Length: 0
	}

	public int MaxDungeonsFactionEnergy
	{
		 get { } //Length: 0
	}

	public float MaxDynamicPowerShift
	{
		 get { } //Length: 0
	}

	public int MaxHeroesSlots
	{
		 get { } //Length: 0
	}

	public int MaxNameCharacters
	{
		 get { } //Length: 0
	}

	public int MaxStaminaArena
	{
		 get { } //Length: 0
	}

	public int MaxUnitsSlots
	{
		 get { } //Length: 0
	}

	public int MinNameCharacters
	{
		 get { } //Length: 0
	}

	public Color MissionCompleteColor
	{
		 get { } //Length: 0
	}

	public Color MissionOpenColor
	{
		 get { } //Length: 0
	}

	public Color MissionPreview
	{
		 get { } //Length: 0
	}

	public float ModifierA
	{
		 get { } //Length: 0
	}

	public float ModifierB
	{
		 get { } //Length: 0
	}

	public float ModifierC
	{
		 get { } //Length: 0
	}

	public CardInfoPage OfferWindow
	{
		 get { } //Length: 0
	}

	public CardInfoPage PossibleLoot
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ResourceType> PossibleLootArena
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ResourceType> PossibleLootDungeons
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> PossibleLootDungeonsCustom
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> PossibleLootTowerCustom
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Color> RarityColors
	{
		 get { } //Length: 0
	}

	public CardInfoPage ReceivedLoot
	{
		 get { } //Length: 0
	}

	public int RegenerationSkipTicketsCount
	{
		 get { } //Length: 0
	}

	public int SkipCraftGems
	{
		 get { } //Length: 0
	}

	public int StaminaArenaRegenBaseValue
	{
		 get { } //Length: 0
	}

	public bool StaminaCanOverflow
	{
		 get { } //Length: 0
	}

	public int StaminaRegenBaseValue
	{
		 get { } //Length: 0
	}

	public int StartCoins
	{
		 get { } //Length: 0
	}

	public float StrengthMultiplier
	{
		 get { } //Length: 0
	}

	public float StrengthMultiplierEpic
	{
		 get { } //Length: 0
	}

	public float StrengthMultiplierLegendary
	{
		 get { } //Length: 0
	}

	public string SubjectMail
	{
		 get { } //Length: 0
	}

	public CardInfoPage SummonResult
	{
		 get { } //Length: 0
	}

	public CardInfoPage SummonWindow
	{
		 get { } //Length: 0
	}

	public string SupportMail
	{
		 get { } //Length: 0
	}

	public float TowerCloseDelay
	{
		 get { } //Length: 0
	}

	public IDataPrice TowerPriceData
	{
		 get { } //Length: 0
	}

	public float TowerSkipDelay
	{
		 get { } //Length: 0
	}

	public int TowerStaminaRegenBaseValue
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> Units
	{
		 get { } //Length: 0
	}

	public bool UseLegacyGetProfileLogic
	{
		 get { } //Length: 0
	}

	public float XPBoostProc
	{
		 get { } //Length: 0
	}

	public int get_ActiveDaysHistoryLength() { }

	public bool get_ActiveOnArena() { }

	public bool get_ActiveOnLink() { }

	public bool get_ActiveOnPay() { }

	public int get_ArenaFreeRefreshBaseValue() { }

	public int get_AutoplayAvailableStartChapter() { }

	public int get_ChangeNamePrice() { }

	public CardInfoPage get_CodexWindow() { }

	public int get_DeckSyncDelay() { }

	public float get_EvolutionRatio() { }

	public int get_FortuneSpinRefreshBaseValue() { }

	public CardInfoPage get_FragmentWindow() { }

	public int get_FreeCommonChipRegenBaseValue() { }

	public CardInfoPage get_GuildWindow() { }

	public CardInfoPage get_LiveOpsRewardWindow() { }

	public int get_MaxDungeonsAllEnergy() { }

	public int get_MaxDungeonsFactionEnergy() { }

	public float get_MaxDynamicPowerShift() { }

	public int get_MaxHeroesSlots() { }

	public int get_MaxNameCharacters() { }

	public int get_MaxStaminaArena() { }

	public int get_MaxUnitsSlots() { }

	public int get_MinNameCharacters() { }

	public Color get_MissionCompleteColor() { }

	public Color get_MissionOpenColor() { }

	public Color get_MissionPreview() { }

	public float get_ModifierA() { }

	public float get_ModifierB() { }

	public float get_ModifierC() { }

	public CardInfoPage get_OfferWindow() { }

	public CardInfoPage get_PossibleLoot() { }

	public IReadOnlyList<ResourceType> get_PossibleLootArena() { }

	public IReadOnlyList<ResourceType> get_PossibleLootDungeons() { }

	public IReadOnlyList<String> get_PossibleLootDungeonsCustom() { }

	public IReadOnlyList<String> get_PossibleLootTowerCustom() { }

	public IReadOnlyList<Color> get_RarityColors() { }

	public CardInfoPage get_ReceivedLoot() { }

	public int get_RegenerationSkipTicketsCount() { }

	public int get_SkipCraftGems() { }

	public int get_StaminaArenaRegenBaseValue() { }

	public bool get_StaminaCanOverflow() { }

	public int get_StaminaRegenBaseValue() { }

	public int get_StartCoins() { }

	public float get_StrengthMultiplier() { }

	public float get_StrengthMultiplierEpic() { }

	public float get_StrengthMultiplierLegendary() { }

	public string get_SubjectMail() { }

	public CardInfoPage get_SummonResult() { }

	public CardInfoPage get_SummonWindow() { }

	public string get_SupportMail() { }

	public float get_TowerCloseDelay() { }

	public IDataPrice get_TowerPriceData() { }

	public float get_TowerSkipDelay() { }

	public int get_TowerStaminaRegenBaseValue() { }

	public IReadOnlyList<String> get_Units() { }

	public bool get_UseLegacyGetProfileLogic() { }

	public float get_XPBoostProc() { }

	public Color GetColor(ColorType colorType) { }

	public DateTime GetGroupUpdateTime(string tag) { }

	public Color GetSkillColor(AbilityRarityType abilityRarityType) { }

	public IDataRedirect RedirectData(RedirectZone zone) { }

}

