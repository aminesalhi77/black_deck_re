namespace BlackDeck;

public static class ConfigEnums
{
	internal enum AbilityDurationType
	{
		Turn = 0,
		AfterTurnTriggers = 1,
		EnemyTurn = 2,
		AfterEnemyTurnTriggers = 3,
	}

	internal enum AbilityEffectQualityType
	{
		None = 0,
		Neutral = 1,
		Positive = 2,
		Negative = 3,
	}

	[Obsolete("Use SpriteNameAttribute")]
	internal enum AbilityIconType
	{
		None = 0,
		Strike = 1,
		Bomb = 2,
		Buff = 3,
		Buff_granter = 4,
		Changeling = 5,
		Crow_curse = 6,
		Death_ability = 7,
		Death_ability_granter = 8,
		Debuff = 9,
		Divine_shield = 10,
		Element_buff_fire = 11,
		Element_buff_frost = 12,
		Element_buff_lightning = 13,
		Element_buff_poison = 14,
		Element_debuff_fire = 15,
		Element_debuff_frost = 16,
		Element_debuff_lightning = 17,
		Element_debuff_poison = 18,
		Element_immunity = 19,
		Elemental_immunity_granter = 20,
		Evasion = 21,
		Evasion_granter = 22,
		Fire = 23,
		Frost = 24,
		Generic_ability = 25,
		Heal = 26,
		Heal_granter = 27,
		Hex_transform = 28,
		Lightning = 29,
		Madness = 30,
		Madness_granter = 31,
		Random = 32,
		Phoenix_egg = 33,
		Piercing = 34,
		Poison = 35,
		Protection = 36,
		Protection_granter = 37,
		Strike_death = 38,
		Repeated_debuff = 39,
		Repeated_heal = 40,
		Repeated_shield = 41,
		Ressurection = 42,
		Resurrect_granter = 43,
		Self_buff = 44,
		Self_debuff = 45,
		Self_heal = 46,
		Self_transform = 47,
		Slayer = 48,
		Summoning = 49,
		Transform = 50,
		Treason = 51,
		Vampirism = 52,
		Acc_buff = 53,
		Acc_debuff = 54,
		Aura_Acc = 55,
		Aura_CriChance = 56,
		Aura_CriDmg = 57,
		Aura_SpellBlock = 58,
		Aura_Str = 59,
		Block_buff = 60,
		Block_debuff = 61,
		Crit_chance_buff = 62,
		Crit_chance_debuff = 63,
		Crit_dmg_buff = 64,
		Crit_dmg_debuff = 65,
		Retaliation = 66,
		Attack_ability = 67,
		Deflect = 68,
		Fire_resist = 69,
		Frost_resist = 70,
		Poison_resist = 71,
		Shock_resist = 72,
		Buff_melee = 73,
		Buff_ranged = 74,
		Buff_flying = 75,
		Buff_magic = 76,
		Fire_add = 77,
		Frost_add = 78,
		Lightning_add = 79,
		Poison_add = 80,
		Strike_add = 81,
		RangeRetaliate = 82,
		RangePlusDmg = 83,
		MeleeDD = 84,
		MagicDmg = 85,
		CardSteal = 86,
		Stealth = 87,
		Focus = 88,
		Piercing_granter = 89,
		Divine_shield_granter = 90,
		Target_heal = 91,
		Yaga_curse = 92,
		Yaga_curse_on_target = 93,
		Trample = 94,
		Reaper = 95,
		Enrage = 96,
		Spore = 97,
		Spore_buff = 98,
		Spore_defend = 99,
		Spore_attack = 100,
		Spore_bomb = 101,
		Suppress_summon_aura = 102,
		Absorb = 103,
		AntispellShield = 104,
		Benediction = 105,
		CoupDeGrace = 106,
		Luck = 107,
		SecondBreathe = 108,
		Set_Bomb = 1000,
		Set_CritDamage = 1001,
		Set_CritRate = 1002,
		Set_Crusher = 1003,
		Set_Divine_CritDamage = 1004,
		Set_Divine_CritRate = 1005,
		Set_Divine_Evasion = 1006,
		Set_Divine_Savage = 1007,
		Set_Divine_Serene = 1008,
		Set_Divine_Thorns = 1009,
		Set_ElementResist = 1010,
		Set_Evasion = 1011,
		Set_Fire = 1012,
		Set_FireResist = 1013,
		Set_Frost = 1014,
		Set_FrostResist = 1015,
		Set_Immortal = 1016,
		Set_Lifesteal = 1017,
		Set_LifestealPlus = 1018,
		Set_Reaper = 1019,
		Set_Regeneration = 1020,
		Set_RegenerationPlus = 1021,
		Set_Resurrection = 1022,
		Set_Savage = 1023,
		Set_Serene = 1024,
		Set_Shield_Fire = 1025,
		Set_Shield_Shock = 1026,
		Set_Shield_Toxic = 1027,
		Set_Shield = 1028,
		Set_ShockResist = 1029,
		Set_Stealthy = 1030,
		Set_StrengthBase = 1031,
		Set_StrengthNeutral = 1032,
		Set_Strike = 1033,
		Set_Taunting = 1034,
		Set_Thorns = 1035,
		Set_Toxic = 1036,
		Set_ToxicResist = 1037,
		Set_Shield_Frost = 1038,
		Set_Shock = 1039,
	}

	internal enum AbilityPhaseOutType
	{
		None = 0,
		Default = 1,
		God = 2,
	}

	internal enum AbilityRarityType
	{
		Default = 0,
		Epic = 1,
		Legendary = 2,
		Foil = 3,
	}

	internal enum AbilitySkillsInheritSource
	{
		None = 0,
		Owner = 1,
		Source = 2,
		Target = 3,
	}

	internal enum AbilitySlot
	{
		Unknown = -1,
		Attack = 0,
		Passive1 = 1,
		Passive2 = 2,
		Hero = 3,
		Foil = 4,
		Trait = 5,
	}

	internal enum AbilityStatsType
	{
		None = 0,
		Accuracy = 1,
		SpellBlock = 2,
		CriticalChance = 3,
		CriticalDamage = 4,
		Strength = 5,
		StrengthPercentage = 6,
		AntiCriticalChance = 7,
		AntiCriticalDamage = 8,
	}

	internal enum AbilitySummonSource
	{
		Card = 0,
		Owner = 1,
		Source = 2,
		Target = 3,
	}

	internal enum AbilityTargetFilterType
	{
		None = 0,
		Target = 1,
		Targets = 2,
		NotTarget = 3,
		NotTargets = 4,
		TargetNeighbors = 5,
		TargetNeighborsExclusive = 6,
	}

	internal enum AbilityTargetPriorityMode
	{
		Random = 0,
		HighestMaxStrength = 1,
		LowestMaxStrength = 2,
		HighestCurrentStrength = 3,
		LowestCurrentStrength = 4,
		HighestModifiedStrength = 5,
		LowestModifiedStrength = 6,
		HighestHealth = 7,
		LowestHealth = 8,
		HighestCardPower = 9,
		LowestCardPower = 10,
	}

	internal enum AbilityTargetType
	{
		None = 0,
		Self = 1,
		Source = 2,
		Allies = 3,
		OtherAllies = 4,
		Enemies = 5,
		All = 6,
		AllOthers = 7,
		OthersEnemies = 8,
		OwnAltar = 9,
		EnemyAltar = 10,
		SelfNeighbors = 11,
		SelfNeighborsExclusive = 12,
		SourceNeighbors = 13,
		SourceNeighborsExclusive = 14,
		Anything = 15,
	}

	internal enum AbilityTriggerType
	{
		None = 0,
		Static = 1,
		Spawn = 2,
		Death = 3,
		BeforeAttack = 4,
		Attack = 5,
		BeforeDefend = 6,
		Defend = 7,
		Kill = 8,
		Turn = 9,
		EnemyTurn = 10,
		OnCardSpawn = 11,
		OnCardDeath = 12,
		InflictDamage = 13,
		TakeDamage = 14,
		OnCardDamage = 15,
		OnCreate = 16,
		AfterAttack = 17,
		AfterDefend = 18,
		OnTransformation = 19,
		OnDistribute = 20,
		BeforeGiftCards = 21,
		OnPhaseIn = 22,
		GuildBossActivation1 = 23,
		GuildBossActivation2 = 24,
		InflictDamageOverflow = 25,
		TakeDamageOverflow = 26,
		OnCardDamageOverflow = 27,
		OnShieldBreak = 28,
		OnShieldPenetrated = 29,
		OnCardAttack = 30,
		AltarActivation1 = 31,
		Reincarnate = 32,
		OnReincarnate = 33,
		StartBattle = 34,
		AfterAllyAltarActivation = 35,
		AfterEnemyAltarActivation = 36,
		AltarActivation2 = 37,
		StartTurn = 38,
		StartEnemyTurn = 39,
		OnCardParry = 40,
	}

	internal enum AbilityType
	{
		None = 0,
		Attack = 1,
		Buff = 2,
		Debuff = 3,
		Fire = 4,
		Frost = 5,
		Lightning = 6,
		Poison = 7,
		BossShield = 8,
		Damage = 9,
		Destroy = 10,
		Dispel = 11,
		Distribute = 12,
		Evasion = 13,
		Heal = 14,
		Idle = 15,
		ModifyAttackPattern = 16,
		ModifyValue = 17,
		ModifyDuration = 18,
		Piercing = 19,
		Protection = 20,
		Resist = 21,
		Resurrection = 22,
		Shield = 23,
		StatBuff = 24,
		StatDebuff = 25,
		Stealth = 26,
		Summoning = 27,
		SuppressAbility = 28,
		SuppressEffect = 29,
		Transformation = 30,
		Trigger = 31,
		ChainDamage = 32,
		StatEffect = 33,
		DamageMultiplier = 34,
		ForceMelee = 35,
		ChangeControl = 36,
		Focus = 37,
		LimitEffectValue = 38,
		PhaseOut = 39,
		Trample = 40,
		ChargeAltar = 41,
		ModifyAltarDamage = 42,
		ActiveHeal = 43,
		WarriorSecondWind = 44,
		TankArmor = 45,
		MageLuck = 46,
		SupportBuff = 47,
		SupportPurify = 48,
		SupportParry = 49,
		RogueDagger = 50,
	}

	internal enum AbilityValueType
	{
		None = 0,
		TargetPower = 1,
		TargetCurrentPower = 2,
		SourcePower = 3,
		SourceCurrentPower = 4,
		TriggerValue = 5,
		OwnerPower = 6,
		OwnerCurrentPower = 7,
		TargetModifiedPower = 8,
		SourceModifiedPower = 9,
		OwnerModifiedPower = 10,
		InheritOwnerStats = 11,
		InheritTargetStats = 12,
		InheritSourceStats = 13,
		TriggerTargetMaxPower = 14,
		TriggerTargetCurrentPower = 15,
		TriggerTargetModifiedPower = 16,
		InheritTriggerTargetStats = 17,
	}

	internal enum AIMode
	{
		Random = 0,
		Smart = 1,
		Varied = 2,
	}

	internal enum AttackPattern
	{
		Default = 0,
		Cross = 1,
		LineVertical = 2,
		LineHorizontal = 3,
		Random = 4,
		All = 5,
	}

	internal enum AttackTypes
	{
		Melee = 0,
		Ranged = 1,
		Flying = 2,
		Magic = 3,
		Count = 4,
	}

	internal enum AutoEquipState
	{
		Locked = 0,
		AutoEquip = 1,
		AutoEquipWithAlert = 2,
		Undo = 3,
		NoPowerfulCards = 4,
		NoLeaderCard = 5,
	}

	internal enum BattleCardEffectBoostType
	{
		None = 0,
		Boost = 1,
		Deboost = 2,
	}

	internal enum BattleCardStateType
	{
		Unknown = 0,
		Spawn = 1,
		InFight = 2,
		Dying = 3,
		InGrave = 4,
		Died = 5,
		Dead = 6,
		Summoning = 7,
		Transformation = 8,
		ChangeControl = 9,
		InDeck = 10,
		OnDesk = 11,
		OnCache = 12,
		Ready = 13,
		AdResurrect = 14,
		GodPhaseOut = 15,
		SecondWind = 16,
	}

	internal enum BattleTeamType
	{
		Ally = 0,
		Enemy = 1,
	}

	internal enum BuildingType
	{
		GemMine = 0,
		SparringPit = 1,
	}

	internal enum CampaignStatus
	{
		Close = 0,
		Open = 1,
		Normal = 2,
		Hard = 3,
		Brutal = 4,
		Nightmare = 5,
	}

	internal enum CardAnimationEffectsType
	{
		None = 0,
		SecondChance = 1,
		SupportSpellCast = 2,
	}

	internal enum CardCanvasEffectsType
	{
		None = 0,
		Devine_Shield = 1,
		Boss_Shield = 2,
		Target = 3,
		Boost_Glow = 4,
		Deboost_Glow = 5,
		Stealth = 6,
		Devine_Shield_Square = 7,
		Enrage_Square = 8,
		Target_Square = 9,
		Madness = 10,
		Fungus = 11,
		Fungus_Square = 12,
		HunterMark = 13,
		Stealth_Square = 14,
	}

	internal enum CardClassType
	{
		None = 0,
		Tank = 1,
		Mage = 2,
		Warrior = 3,
		Support = 4,
		Rogue = 5,
	}

	internal enum CardInfoPage
	{
		None = -1,
		Start = 0,
		LevelCap = 1,
		Max = 2,
	}

	internal enum CardOrderEffectsType
	{
		Default = 0,
		Overhead = 1,
	}

	internal enum CardParticleEffectsType
	{
		None = 0,
		Default_Damage = 1,
		Poison_Damage = 2,
		Frost_Damage = 3,
		Fire_Damage = 4,
		Lightning_Damage = 5,
		Blood_Damage = 6,
		Boost = 7,
		Cast = 8,
		Death = 9,
		Death_Boss = 10,
		Deboost = 11,
		Devine_Shield_Destroy = 12,
		Fire_Boost = 13,
		Grave = 14,
		Heal = 15,
		Poison_Boost = 16,
		Revive = 17,
		Spell_Use = 18,
		Summoning = 19,
		Transform = 20,
		EatSpell = 21,
		Grave_Square = 22,
		Revive_Square = 23,
		Spell_Use_Square = 24,
		Cast_Square = 25,
		Stealth_Square = 26,
		Death_Square = 27,
		Transform_Square = 28,
		EatSpell_Square = 29,
		Boost_Square = 30,
		Deboost_Square = 31,
		Fire_Boost_Square = 32,
		BloodQueenAttack_Square = 33,
		DemonKingAttack_Square = 34,
		Devine_Shield_Destroy_Square = 35,
		Heal_Square = 36,
		Default_Damage_Square = 37,
		Poison_Damage_Square = 38,
		Frost_Damage_Square = 39,
		Fire_Damage_Square = 40,
		Lightning_Damage_Square = 41,
		Blood_Damage_Square = 42,
		Support_Buff = 43,
		Support_Cast = 44,
	}

	internal enum CardSkinsInspectMode
	{
		Unassigned = 0,
		Max = 1,
		Simple = 2,
	}

	internal enum CardSkinState
	{
		None = 0,
		Locked = 1,
		Unassigned = 2,
		UpgradeReady = 3,
		MaxLevel = 4,
		CodexUnassigned = 5,
		Simple = 6,
	}

	internal enum CardTypes
	{
		None = -1,
		Unit = 0,
		Hero = 1,
		Boss = 2,
		DungeonBoss = 3,
		GuildBoss = 4,
		God = 5,
		Altar = 6,
	}

	internal enum ColorType
	{
		White = 0,
		Green = 1,
		Red = 2,
		Black = 3,
		Yellow = 4,
		Violet = 5,
	}

	internal enum ConditionCompare
	{
		Equal = 0,
		NotEqual = 1,
		GreaterThan = 2,
		GreaterThanOrEqual = 3,
		LessThan = 4,
		LessThanOrEqual = 5,
	}

	internal enum CountryCode
	{
		None = 0,
		AF = 1,
		AX = 2,
		AL = 3,
		DZ = 4,
		AS = 5,
		AD = 6,
		AO = 7,
		AI = 8,
		AQ = 9,
		AG = 10,
		AR = 11,
		AM = 12,
		AW = 13,
		AU = 14,
		AT = 15,
		AZ = 16,
		BS = 17,
		BH = 18,
		BD = 19,
		BB = 20,
		BY = 21,
		BE = 22,
		BZ = 23,
		BJ = 24,
		BM = 25,
		BT = 26,
		BO = 27,
		BQ = 28,
		BA = 29,
		BW = 30,
		BV = 31,
		BR = 32,
		IO = 33,
		BN = 34,
		BG = 35,
		BF = 36,
		BI = 37,
		KH = 38,
		CM = 39,
		CA = 40,
		CV = 41,
		KY = 42,
		CF = 43,
		TD = 44,
		CL = 45,
		CN = 46,
		CX = 47,
		CC = 48,
		CO = 49,
		KM = 50,
		CG = 51,
		CD = 52,
		CK = 53,
		CR = 54,
		CI = 55,
		HR = 56,
		CU = 57,
		CW = 58,
		CY = 59,
		CZ = 60,
		DK = 61,
		DJ = 62,
		DM = 63,
		DO = 64,
		EC = 65,
		EG = 66,
		SV = 67,
		GQ = 68,
		ER = 69,
		EE = 70,
		ET = 71,
		FK = 72,
		FO = 73,
		FJ = 74,
		FI = 75,
		FR = 76,
		GF = 77,
		PF = 78,
		TF = 79,
		GA = 80,
		GM = 81,
		GE = 82,
		DE = 83,
		GH = 84,
		GI = 85,
		GR = 86,
		GL = 87,
		GD = 88,
		GP = 89,
		GU = 90,
		GT = 91,
		GG = 92,
		GN = 93,
		GW = 94,
		GY = 95,
		HT = 96,
		HM = 97,
		VA = 98,
		HN = 99,
		HK = 100,
		HU = 101,
		IS = 102,
		IN = 103,
		ID = 104,
		IR = 105,
		IQ = 106,
		IE = 107,
		IM = 108,
		IL = 109,
		IT = 110,
		JM = 111,
		JP = 112,
		JE = 113,
		JO = 114,
		KZ = 115,
		KE = 116,
		KI = 117,
		KP = 118,
		KR = 119,
		KW = 120,
		KG = 121,
		LA = 122,
		LV = 123,
		LB = 124,
		LS = 125,
		LR = 126,
		LY = 127,
		LI = 128,
		LT = 129,
		LU = 130,
		MO = 131,
		MK = 132,
		MG = 133,
		MW = 134,
		MY = 135,
		MV = 136,
		ML = 137,
		MT = 138,
		MH = 139,
		MQ = 140,
		MR = 141,
		MU = 142,
		YT = 143,
		MX = 144,
		FM = 145,
		MD = 146,
		MC = 147,
		MN = 148,
		ME = 149,
		MS = 150,
		MA = 151,
		MZ = 152,
		MM = 153,
		NA = 154,
		NR = 155,
		NP = 156,
		NL = 157,
		NC = 158,
		NZ = 159,
		NI = 160,
		NE = 161,
		NG = 162,
		NU = 163,
		NF = 164,
		MP = 165,
		NO = 166,
		OM = 167,
		PK = 168,
		PW = 169,
		PS = 170,
		PA = 171,
		PG = 172,
		PY = 173,
		PE = 174,
		PH = 175,
		PN = 176,
		PL = 177,
		PT = 178,
		PR = 179,
		QA = 180,
		RE = 181,
		RO = 182,
		RU = 183,
		RW = 184,
		BL = 185,
		SH = 186,
		KN = 187,
		LC = 188,
		MF = 189,
		PM = 190,
		VC = 191,
		WS = 192,
		SM = 193,
		ST = 194,
		SA = 195,
		SN = 196,
		RS = 197,
		SC = 198,
		SL = 199,
		SG = 200,
		SX = 201,
		SK = 202,
		SI = 203,
		SB = 204,
		SO = 205,
		ZA = 206,
		GS = 207,
		SS = 208,
		ES = 209,
		LK = 210,
		SD = 211,
		SR = 212,
		SJ = 213,
		SZ = 214,
		SE = 215,
		CH = 216,
		SY = 217,
		TW = 218,
		TJ = 219,
		TZ = 220,
		TH = 221,
		TL = 222,
		TG = 223,
		TK = 224,
		TO = 225,
		TT = 226,
		TN = 227,
		TR = 228,
		TM = 229,
		TC = 230,
		TV = 231,
		UG = 232,
		UA = 233,
		AE = 234,
		GB = 235,
		US = 236,
		UM = 237,
		UY = 238,
		UZ = 239,
		VU = 240,
		VE = 241,
		VN = 242,
		VG = 243,
		VI = 244,
		WF = 245,
		EH = 246,
		YE = 247,
		ZM = 248,
		ZW = 249,
	}

	internal enum DayOfWeek
	{
		None = 0,
		Monday = 1,
		Tuesday = 2,
		Wednesday = 3,
		Thursday = 4,
		Friday = 5,
		Saturday = 6,
		Sunday = 7,
	}

	internal enum DeckType
	{
		SimpleDeck = 0,
		ArenaDefendDeck = 1,
		GuildBossDeck = 2,
		GuildWarDefendDeck = 3,
		GuildWarAttackDeck = 4,
		GuildWarGodsDefendDeck = 5,
		GuildWarGodsAttackDeck = 6,
		DungeonFactions = 7,
	}

	internal enum Difficult
	{
		Normal = 0,
		Hard = 1,
		Brutal = 2,
		Nightmare = 3,
		Count = 4,
	}

	internal enum EquipUnEquipEquipmentEventSource
	{
		Manually = 0,
		AutoEquip = 1,
		DeckAutoEquip = 2,
	}

	internal enum FractionType
	{
		None = 0,
		Desert = 1,
		FarLands = 2,
		GreatForest = 3,
		Kalam = 4,
		LostCoast = 5,
		Necropolis = 6,
		Outsiders = 7,
		StormMountains = 8,
		Swamplands = 9,
		Wasteland = 10,
		Count = 11,
	}

	internal enum FuseType
	{
		Main = 0,
		Sub = 1,
	}

	internal enum GameItemType
	{
		None = 0,
		Currency = 1,
		Token = 2,
		Ingredient = 3,
		CardUnit = 4,
		CardHero = 5,
		EventScore = 6,
		Equipment = 7,
		LootPackages = 8,
		CardShard = 9,
		FeaturedSummonCurrency = 10,
		LuckyBoard = 11,
		BattlePassExp = 12,
		Avatar = 13,
		LiveOpsCurrency = 14,
		GodShard = 15,
		AltarShard = 16,
		SoftCurrency = 17,
		CardSkin = 18,
	}

	internal enum GameMode
	{
		None = 0,
		Campaign = 1,
		Dungeon = 2,
		Arena = 3,
		Tower = 4,
		GuildBoss = 5,
		GuildWar = 6,
		GuildWarGods = 7,
	}

	internal enum GuildBossDifficulty
	{
		None = 0,
		Normal = 1,
		Hard = 2,
		Brutal = 3,
		Insane = 4,
		Hell = 5,
		Eclipse = 6,
	}

	internal enum GuildBossType
	{
		None = 0,
		GuildBoss1 = 1,
		GuildBoss2 = 2,
	}

	internal enum GuildRoleAction
	{
		None = 0,
		GuildEdit = 1,
		PublishAnnouncement = 2,
		JoinAcceptReject = 3,
		FragmentsHelpRequest = 4,
		FragmentsHelpSend = 5,
		SelectChampions = 6,
	}

	internal enum GuildWarLeague
	{
		None = 0,
		Bronze = 1,
		Silver = 2,
		Gold = 3,
		Crystal = 4,
	}

	internal enum GuildWarPosition
	{
		None = 0,
		Citadel = 1,
		WestBastion = 2,
		Laboratory = 3,
		MainGate = 4,
		Library = 5,
		EastBastion = 6,
		Barracks = 7,
		Armory = 8,
		Storage = 9,
		Port = 10,
	}

	internal enum GuildWarReward
	{
		None = 0,
		SeasonLeaderboard = 1,
		MVPLeaderboardAttack = 2,
		MVPLeaderboardDefend = 3,
		VictoryChampion = 4,
		VictoryBasic = 5,
		Tie = 6,
		Lose = 7,
	}

	internal enum LiveOpsEventType
	{
		None = 0,
		TournamentEvent = 1,
		ProgressionEvent = 2,
		SummonEvent_GuaranteedCard = 3,
		SummonEvent_IncreasedDrops = 4,
		FeaturedSummonEvent = 5,
		BattlePassEvent = 6,
		TempleRaiding = 7,
		BattlePassTournamentEvent = 8,
		ShopEvent = 9,
		ShopSubEvent = 10,
		TrophyRoadEvent = 11,
		SeasonEvent = 12,
	}

	internal enum LiveOpsType
	{
		Upgrade = 0,
		Summon = 1,
		ArtifactUpgrade = 2,
		ArtifactLoot = 3,
	}

	internal enum LockFeature
	{
		None = 0,
		Artifacts = 1,
		Dungeons = 2,
		Tower = 3,
		Arena = 4,
		CardLevelUp = 5,
		CardEvolve = 6,
		CardAscend = 7,
		CardAbilityUpgrade = 8,
		Quests = 9,
		Challenges = 10,
		TownHall = 11,
		GemMine = 12,
		SparringPit = 13,
		Market = 14,
		FragmentSummon = 15,
		Fuse = 16,
		ActivityRewards = 17,
		Codex = 18,
		ArtifactAccessories = 19,
		ReplayButton = 20,
		SkipTicket = 21,
		Foil = 22,
		XpBoost = 23,
		LiveOps = 24,
		AutoEquipArtifacts = 25,
		AdRewards = 26,
		AdInterstitial = 27,
		OfferStartTimeTriggers = 28,
		TestSocket = 29,
		Guilds = 30,
		RequestGuildHelp = 31,
		GuildLegendarySundayEvent = 32,
		AdTicket = 33,
		WheelOfFortune = 34,
		LuckyBoard = 35,
		Offerwall = 36,
		AutoEquipDeck = 37,
		TownHallCardClasses = 38,
		TownHallLevelCap = 39,
		CardConverter = 40,
		CardSkins = 41,
		DungeonFactions = 42,
	}

	internal enum LockSlotType
	{
		Unlock = 0,
		Rank = 1,
		Ascension = 2,
	}

	internal enum LoginErrorType
	{
		Unknown = 0,
		ErrorLinkedOther = 1,
	}

	internal enum LoginProviderType
	{
		None = 0,
		DeviceAndroid = 1,
		DeviceIOS = 2,
		GooglePlay = 3,
		Facebook = 4,
		AppleSignIn = 5,
		CustomId = 6,
		BackendLink = 7,
	}

	internal enum LoginSourceType
	{
		Launch = 0,
		Manual = 1,
	}

	internal enum LootGroupType
	{
		And = 0,
		Or = 1,
		Choice = 2,
		LuckyBoard = 3,
	}

	internal enum LootMode
	{
		None = -1,
		Amount = 0,
		Chance = 1,
		Group = 2,
		BattleItemByRank = 3,
		DailyEssenceOffer = 4,
		ItemGeneration = 5,
		Package = 6,
		PoolFragment = 7,
		MoneyBox = 8,
		MoneyBoxReward = 9,
		FeaturedSummonCurrency = 10,
		Avatar = 11,
		AvatarRange = 12,
		LiveOpsCurrency = 13,
	}

	internal enum MaterialType
	{
		None = 0,
		Grayscale = 1,
	}

	internal enum NotificationMorningAddiction
	{
		None = 0,
		BeforeMorning = 1,
		AfterMorning = 2,
	}

	internal enum NotificationType
	{
		None = 0,
		LiveOpsStart = 1,
		LiveOpsEnd = 2,
		ArenaNewSeason = 3,
		ArenaMilestone = 4,
		ShopFreeEliteChip = 5,
		DailyRewards = 6,
		Tower = 7,
		DailyQuests = 8,
		FreeOffer = 9,
		FullStamina = 10,
		RestoredStamina = 11,
		RestoredArenaStamina = 12,
		GemMine = 13,
		SparringPit = 14,
		WheelOfFortuneFreeSpin = 15,
		GuildRequestFragments = 16,
		GuildWar = 17,
	}

	internal enum NotificationWindowType
	{
		Mission = 0,
		EventScore = 1,
		FragmentsReceived = 2,
	}

	internal enum OverrideCardItemId
	{
		None = 0,
		RareCardForAscend = 1,
		Gods = 2,
	}

	internal enum ParticleArrowType
	{
		None = 0,
		Default_Ball = 1,
		Poison_Ball = 2,
		Frost_Ball = 3,
		Fire_Ball = 4,
		Lightning_Wave = 5,
		Blood_Ball = 6,
		Default_Wave = 7,
		Poison_Wave = 8,
		Frost_Wave = 9,
		Fire_Wave = 10,
		Lightning_Ball = 11,
		Blood_Wave = 12,
		Summon_Ball = 13,
		Bhaal_Ball = 14,
		Vlada_Ball = 15,
		GreenAltarBall = 16,
		RedAltarBall = 17,
		RogueDaggerBall = 18,
	}

	internal enum PurchasedCurrency
	{
		Gem = 0,
		Coin = 1,
		Money = 2,
	}

	internal enum PurchasedProduct
	{
		Gem = 0,
		Coin = 1,
		Resource = 2,
		Summon = 3,
		Revive = 4,
		Package = 5,
	}

	internal enum RankType
	{
		None = 0,
		Rank1 = 1,
		Rank2 = 2,
		Rank3 = 3,
		Rank4 = 4,
		Rank5 = 5,
		Rank6 = 6,
	}

	internal enum RarityType
	{
		None = 0,
		Common = 1,
		Uncommon = 2,
		Rare = 3,
		Epic = 4,
		Legendary = 5,
	}

	internal enum RedirectType
	{
		None = 0,
		Campaign = 1,
		PVP = 2,
		Shop = 3,
		QuestDaily = 4,
		QuestUnique = 5,
	}

	internal enum RedirectZone
	{
		None = 0,
		NotEnoughCoins = 1,
		SummonCommon = 2,
		SummonDaily = 3,
		SummonHero = 4,
		SummonUnit = 5,
	}

	internal enum ResourceType
	{
		None = -1,
		Experience = 0,
		Coin = 1,
		Gem = 2,
		CardsIncome = 3,
		CardsIncomeMax = 4,
		SummonChip = 5,
		EpicHeroSummonChip = 6,
		EpicUnitSummonChip = 7,
		Stamina = 8,
		Soulstone = 9,
		GreatSoulstone = 10,
		SkipTicket = 11,
		Herbs = 12,
		WoodenPlank = 13,
		IronShard = 14,
		Rope = 15,
		FireStone = 16,
		IceStone = 17,
		SnakeFang = 18,
		MagicPaper = 19,
		FineSteel = 20,
		FineWood = 21,
		Clover = 22,
		ButterflyWing = 23,
		LightningStone = 24,
		BloodStone = 25,
		SunlightShard = 26,
		DragonHorn = 27,
		StarDustOld = 28,
		HarpyFeather = 29,
		DragonBlood = 30,
		UnicornHorn = 31,
		FreeSummonChip = 32,
		DailyReward = 33,
		StaminaArena = 34,
		DailyMissionReloadChip = 35,
		Desert = 36,
		Necropolis = 37,
		FarLands = 38,
		StormMountains = 39,
		Wasteland = 40,
		Outsiders = 41,
		GreatForest = 42,
		LostCoast = 43,
		Kalam = 44,
		Swamplands = 45,
		FractionResource = 46,
		CommonSummonChip = 47,
		FreeCommonSummonChip = 48,
		TowerStamina = 49,
		MoonlightShard = 50,
		XPBrewMelee = 51,
		XPBrewRanged = 52,
		XPBrewFlying = 53,
		XPBrewMagic = 54,
		FoodR1 = 55,
		FoodR2 = 56,
		FoodR3 = 57,
		FoodR4 = 58,
		FoodR5 = 59,
		SoulstoneNeutralT1 = 60,
		SoulstoneNeutralT2 = 61,
		SoulstoneNeutralT3 = 62,
		SoulstoneMeleeT1 = 63,
		SoulstoneMeleeT2 = 64,
		SoulstoneMeleeT3 = 65,
		SoulstoneRangedT1 = 66,
		SoulstoneRangedT2 = 67,
		SoulstoneRangedT3 = 68,
		SoulstoneFlyingT1 = 69,
		SoulstoneFlyingT2 = 70,
		SoulstoneFlyingT3 = 71,
		SoulstoneMagicT1 = 72,
		SoulstoneMagicT2 = 73,
		SoulstoneMagicT3 = 74,
		RareSkillTome = 75,
		EpicSkillTome = 76,
		LegendarySkillTome = 77,
		RegularSummonChip = 78,
		EliteSummonChip = 79,
		HeroicSummonChip = 80,
		MagicSummonChip = 81,
		XPBrewHero = 82,
		HeroSummonChip = 83,
		PremiumSummonChip = 84,
		SoulstoneHeroT1 = 85,
		SoulstoneHeroT2 = 86,
		SoulstoneHeroT3 = 87,
		RestoreStamina = 88,
		RestoreArenaStamina = 89,
		IncreaseCardsGap = 90,
		StaminaRefill = 91,
		ArenaBronzeMedal = 92,
		ArenaSilverMedal = 93,
		ArenaGoldMedal = 94,
		ArenaRefresh = 95,
		ArenaRefill = 96,
		XPBoost = 97,
		NFTSummonChip = 98,
		DisableInterstitialAds = 99,
		Essence = 100,
		AdTicket = 101,
		WheelOfFortuneSpin = 102,
		UnknownSummonChip = 103,
		SummonShard = 104,
		SummonShardRed = 105,
		GuildCoin = 106,
		GuildExp = 107,
		GuildBossEnergy = 108,
		GuildWarEnergy = 109,
		BattlePassExp = 110,
		Pickaxe = 111,
		SummonPumpkin = 112,
		GodsSummonChip = 113,
		GodsXP = 114,
		AltarsXP = 115,
		SummonXmasSock = 116,
		XPBrew = 117,
		SunShard = 118,
		ClassPoint = 119,
		CardLevelPoint = 120,
		StarDust = 121,
		GloryToken = 122,
		RareFiber = 123,
		EpicFiber = 124,
		LegendaryFiber = 125,
		ResetCardSkinToken = 126,
		DungeonsAllEnergy = 127,
		DungeonsFactionEnergy = 128,
		FactionCoinBronze = 129,
		FactionCoinSilver = 130,
		FactionCoinGold = 131,
		COUNT = 132,
	}

	internal enum ResourceTypePos
	{
		CommonSummonChip = 0,
		SummonChip = 1,
		EpicUnitSummonChip = 2,
		EpicHeroSummonChip = 3,
		Soulstone = 4,
		GreatSoulstone = 5,
		SkipTicket = 6,
		Herbs = 7,
		WoodenPlank = 8,
		IronShard = 9,
		Rope = 10,
		FireStone = 11,
		IceStone = 12,
		SnakeFang = 13,
		MagicPaper = 14,
		FineSteel = 15,
		FineWood = 16,
		Clover = 17,
		ButterflyWing = 18,
		LightningStone = 19,
		BloodStone = 20,
		SunlightShard = 21,
		DragonHorn = 22,
		StarDust = 23,
		HarpyFeather = 24,
		DragonBlood = 25,
		UnicornHorn = 26,
		Desert = 27,
		Necropolis = 28,
		FarLands = 29,
		StormMountains = 30,
		Wasteland = 31,
		Outsiders = 32,
		GreatForest = 33,
		LostCoast = 34,
		Kalam = 35,
	}

	internal enum RulesRowType
	{
		None = 0,
		TitleRow_Text = 1,
		Row_Image = 2,
		Row_EventPoints = 3,
		Row_Text = 4,
	}

	internal enum SacrificeTargetType
	{
		None = 0,
		CardLevelUp = 1,
		CardEvolve = 2,
		CardAbilityUpgrade = 3,
		Trait = 4,
	}

	internal enum SelectCardPopupSource
	{
		Fuse = 0,
		SparringPit = 1,
	}

	internal enum ShopPriceType
	{
		Inapp = 0,
		SoftCurrency = 1,
		Resource = 2,
		Free = 3,
	}

	internal enum ShopStockLimitType
	{
		Unlimited = 0,
		Daily = 1,
		Weekly = 2,
		Monthly = 3,
		Once = 4,
		Cooldown = 5,
	}

	internal enum ShopTabs
	{
		Packs = 0,
		Bank = 1,
		GemShop = 2,
		Skins = 3,
		Vip = 4,
		Offers = 5,
		None = 6,
	}

	internal enum SoulStoneType
	{
		None = 0,
		Melee = 1,
		Ranged = 2,
		Hero = 3,
		Neutral = 4,
	}

	internal enum SoundName
	{
		MusicGame = 0,
		MusicMenu = 1,
		MusicBossFight = 2,
		ScreensFade = 3,
		PopUpHide = 4,
		PopUpShow = 5,
		Button = 6,
		CardDrop = 7,
		CardSelect = 8,
		CardDeselect = 9,
		CardDestroy = 10,
		CardUnlock = 11,
		CardResurrection = 12,
		CardDropForUpgrade = 13,
		HeroResurrection = 14,
		LevelComplete = 15,
		LevelFailed = 16,
		Health = 17,
		Damage = 18,
		Buff = 19,
		Debuff = 20,
		Grave = 21,
		Poison = 22,
		Frost = 23,
		Fire = 24,
		Lightning = 25,
		Evasion = 26,
		ShieldDestroy = 27,
		Transformation = 28,
		MeleeAttack = 29,
		RangeAttack = 30,
		Coin = 31,
		Gem = 32,
		Star2 = 33,
		Star3 = 34,
		BoxOpen = 35,
		LootDrop = 36,
		SummonGatesStart = 37,
		SummonGatesReady = 38,
		SummoningInGame = 39,
		LogoReveal = 40,
		LogoDisappear = 41,
		CardUpgrade = 42,
		Trap = 43,
		TipTray = 44,
		WheelOfFortuneSpin = 45,
		WheelOfFortuneWin = 46,
		GuildBossAttack = 47,
		TileDestroy = 48,
		DiggerDoorOpen = 49,
		SummonChipFull = 50,
		CardUnlockX1 = 51,
		CardUnlockX10 = 52,
		CardFlipLegendary = 53,
	}

	internal enum SpecialAbilities
	{
		AttackAbility = 0,
		BlockAbilities = 1,
		BossShieldAbility = 2,
		CloneOnDeath = 3,
		FullResist = 4,
		InCage = 5,
		MaxSelfDebuff = 6,
		ParryDamageAbility = 7,
	}

	internal enum SummonRarityType
	{
		UnitCommon = 0,
		UnitUncommon = 1,
		UnitRare = 2,
		UnitEpic = 3,
		UnitLegendary = 4,
		HeroCommon = 5,
		HeroUncommon = 6,
		HeroRare = 7,
		HeroEpic = 8,
		HeroLegendary = 9,
		LegendaryFeatured = 10,
		Count = 11,
	}

	internal enum TimerStyleType
	{
		TypeGray = 0,
		TypeViolet = 1,
		TypeRed = 2,
	}

	internal enum TimeStatisticKeys
	{
		Year = 0,
		Month = 1,
		Day = 2,
		Week = 3,
		DayOfWeek = 4,
		Hour = 5,
		Minute = 6,
		Second = 7,
		Timestamp = 8,
		DataTime = 9,
		ActiveTime = 10,
	}

	internal enum TransformMode
	{
		Self = 0,
		Source = 1,
		Target = 2,
		Card = 3,
	}

	internal enum TransitionPlace
	{
		None = 0,
		Store = 1,
		Market = 2,
		Campaign = 3,
		Dungeon = 4,
		Arena = 5,
		Tower = 6,
	}

	internal enum TransitionTooltipItemType
	{
		None = 0,
		Guilds = 1,
	}

	internal enum TutorialArrowDirection
	{
		None = 0,
		Up = 1,
		Down = 2,
	}

	internal enum TutorialArrowType
	{
		None = 0,
		Arrow = 1,
		Finger = 2,
	}

	internal enum TutorialBacklightType
	{
		None = 0,
		Up = 1,
		Mask = 2,
	}

	internal enum TutorialItemPosition
	{
		None = 0,
		Up = 1,
		Down = 2,
	}

	internal enum UnlockFeature
	{
		None = 0,
		TownHallCardLevelCap = 1,
	}

	internal enum WeightFilterType
	{
		None = 0,
		Slot = 1,
		Set = 2,
		Rarity = 3,
		Rank = 4,
		PrimaryStat = 5,
	}

	internal enum WeightItemType
	{
		None = 0,
		Slot = 1,
		Set = 2,
		Rarity = 3,
		Rank = 4,
		PrimaryStat = 5,
		SecondaryStat = 6,
		Count = 7,
	}

	internal enum WindowOpenWhen
	{
		Immediately = 0,
		OnClosePrevious = 1,
	}

	internal enum WindowType
	{
		None = 0,
		Default = 1,
		Static = 2,
		Fullscreen = 3,
	}


}

