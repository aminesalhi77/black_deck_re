using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

[assembly: AssemblyVersion("0.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	internal sealed class EmbeddedAttribute : Attribute
	{
		public EmbeddedAttribute()
		{
			throw null;
		}
	}
}
namespace System.Runtime.CompilerServices
{
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			throw null;
		}

		public NullableAttribute(byte[] P_0)
		{
			throw null;
		}
	}
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			throw null;
		}
	}
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		throw null;
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		throw null;
	}
}
namespace BlackDeck
{
	[Serializable]
	public sealed class AntiFreeze : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		private struct <Check>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const float MaxTime = 0.125f;

		private static AntiFreeze _instance;

		private static float _time;

		public static UniTask Check(CancellationToken cancellationToken)
		{
			throw null;
		}

		private void Update()
		{
			throw null;
		}

		public AntiFreeze()
		{
			throw null;
		}
	}
	public enum CollectionType
	{
		Unknown,
		Local,
		Remote,
		Runtime
	}
	[Serializable]
	public enum BackendType
	{
		Unknown = -1,
		Develop,
		Stage,
		Production
	}
	public interface ISummonItem
	{
	}
	public static class ConfigEnums
	{
		public enum ColorType
		{
			White,
			Green,
			Red,
			Black,
			Yellow,
			Violet
		}

		public enum GameMode
		{
			None,
			Campaign,
			Dungeon,
			Arena,
			Tower,
			GuildBoss,
			GuildWar,
			GuildWarGods
		}

		public enum Difficult
		{
			Normal,
			Hard,
			Brutal,
			Nightmare,
			Count
		}

		public enum CampaignStatus
		{
			Close,
			Open,
			Normal,
			Hard,
			Brutal,
			Nightmare
		}

		public enum BattleCardStateType
		{
			Unknown,
			Spawn,
			InFight,
			Dying,
			InGrave,
			Died,
			Dead,
			Summoning,
			Transformation,
			ChangeControl,
			InDeck,
			OnDesk,
			OnCache,
			Ready,
			AdResurrect,
			GodPhaseOut,
			SecondWind
		}

		public enum BattleTeamType
		{
			Ally,
			Enemy
		}

		[Serializable]
		public enum CardTypes
		{
			None = -1,
			Unit,
			Hero,
			Boss,
			DungeonBoss,
			GuildBoss,
			God,
			Altar
		}

		public enum AttackTypes
		{
			Melee,
			Ranged,
			Flying,
			Magic,
			Count
		}

		public enum FractionType
		{
			None,
			Desert,
			FarLands,
			GreatForest,
			Kalam,
			LostCoast,
			Necropolis,
			Outsiders,
			StormMountains,
			Swamplands,
			Wasteland,
			Count
		}

		public enum AttackPattern
		{
			Default,
			Cross,
			LineVertical,
			LineHorizontal,
			Random,
			All
		}

		public enum RankType
		{
			None,
			Rank1,
			Rank2,
			Rank3,
			Rank4,
			Rank5,
			Rank6
		}

		public enum RarityType
		{
			None,
			Common,
			Uncommon,
			Rare,
			Epic,
			Legendary
		}

		public enum SummonRarityType
		{
			UnitCommon,
			UnitUncommon,
			UnitRare,
			UnitEpic,
			UnitLegendary,
			HeroCommon,
			HeroUncommon,
			HeroRare,
			HeroEpic,
			HeroLegendary,
			LegendaryFeatured,
			Count
		}

		public enum TransformMode
		{
			Self,
			Source,
			Target,
			Card
		}

		public enum AbilitySlot
		{
			Unknown = -1,
			Attack,
			Passive1,
			Passive2,
			Hero,
			Foil,
			Trait
		}

		public enum AbilityRarityType
		{
			Default,
			Epic,
			Legendary,
			Foil
		}

		public enum AbilityType
		{
			None,
			Attack,
			Buff,
			Debuff,
			Fire,
			Frost,
			Lightning,
			Poison,
			BossShield,
			Damage,
			Destroy,
			Dispel,
			Distribute,
			Evasion,
			Heal,
			Idle,
			ModifyAttackPattern,
			ModifyValue,
			ModifyDuration,
			Piercing,
			Protection,
			Resist,
			Resurrection,
			Shield,
			StatBuff,
			StatDebuff,
			Stealth,
			Summoning,
			SuppressAbility,
			SuppressEffect,
			Transformation,
			Trigger,
			ChainDamage,
			StatEffect,
			DamageMultiplier,
			ForceMelee,
			ChangeControl,
			Focus,
			LimitEffectValue,
			PhaseOut,
			Trample,
			ChargeAltar,
			ModifyAltarDamage,
			ActiveHeal,
			WarriorSecondWind,
			TankArmor,
			MageLuck,
			SupportBuff,
			SupportPurify,
			SupportParry,
			RogueDagger
		}

		public enum AbilityTriggerType
		{
			None,
			Static,
			Spawn,
			Death,
			BeforeAttack,
			Attack,
			BeforeDefend,
			Defend,
			Kill,
			Turn,
			EnemyTurn,
			OnCardSpawn,
			OnCardDeath,
			InflictDamage,
			TakeDamage,
			OnCardDamage,
			OnCreate,
			AfterAttack,
			AfterDefend,
			OnTransformation,
			OnDistribute,
			BeforeGiftCards,
			OnPhaseIn,
			GuildBossActivation1,
			GuildBossActivation2,
			InflictDamageOverflow,
			TakeDamageOverflow,
			OnCardDamageOverflow,
			OnShieldBreak,
			OnShieldPenetrated,
			OnCardAttack,
			AltarActivation1,
			Reincarnate,
			OnReincarnate,
			StartBattle,
			AfterAllyAltarActivation,
			AfterEnemyAltarActivation,
			AltarActivation2,
			StartTurn,
			StartEnemyTurn,
			OnCardParry
		}

		public enum AbilityDurationType
		{
			Turn,
			AfterTurnTriggers,
			EnemyTurn,
			AfterEnemyTurnTriggers
		}

		public enum AbilityTargetType
		{
			None,
			Self,
			Source,
			Allies,
			OtherAllies,
			Enemies,
			All,
			AllOthers,
			OthersEnemies,
			OwnAltar,
			EnemyAltar,
			SelfNeighbors,
			SelfNeighborsExclusive,
			SourceNeighbors,
			SourceNeighborsExclusive,
			Anything
		}

		public enum AbilityTargetFilterType
		{
			None,
			Target,
			Targets,
			NotTarget,
			NotTargets,
			TargetNeighbors,
			TargetNeighborsExclusive
		}

		public enum AbilityTargetPriorityMode
		{
			Random,
			HighestMaxStrength,
			LowestMaxStrength,
			HighestCurrentStrength,
			LowestCurrentStrength,
			HighestModifiedStrength,
			LowestModifiedStrength,
			HighestHealth,
			LowestHealth,
			HighestCardPower,
			LowestCardPower
		}

		public enum AbilityEffectQualityType
		{
			None,
			Neutral,
			Positive,
			Negative
		}

		public enum AbilityValueType
		{
			None,
			TargetPower,
			TargetCurrentPower,
			SourcePower,
			SourceCurrentPower,
			TriggerValue,
			OwnerPower,
			OwnerCurrentPower,
			TargetModifiedPower,
			SourceModifiedPower,
			OwnerModifiedPower,
			InheritOwnerStats,
			InheritTargetStats,
			InheritSourceStats,
			TriggerTargetMaxPower,
			TriggerTargetCurrentPower,
			TriggerTargetModifiedPower,
			InheritTriggerTargetStats
		}

		public enum AbilityStatsType
		{
			None,
			Accuracy,
			SpellBlock,
			CriticalChance,
			CriticalDamage,
			Strength,
			StrengthPercentage,
			AntiCriticalChance,
			AntiCriticalDamage
		}

		public enum SpecialAbilities
		{
			AttackAbility,
			BlockAbilities,
			BossShieldAbility,
			CloneOnDeath,
			FullResist,
			InCage,
			MaxSelfDebuff,
			ParryDamageAbility
		}

		public enum AbilityIconType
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
			Set_Shock = 1039
		}

		public enum AbilitySummonSource
		{
			Card,
			Owner,
			Source,
			Target
		}

		public enum AbilitySkillsInheritSource
		{
			None,
			Owner,
			Source,
			Target
		}

		public enum LootMode
		{
			None = -1,
			Amount,
			Chance,
			Group,
			BattleItemByRank,
			DailyEssenceOffer,
			ItemGeneration,
			Package,
			PoolFragment,
			MoneyBox,
			MoneyBoxReward,
			FeaturedSummonCurrency,
			Avatar,
			AvatarRange,
			LiveOpsCurrency
		}

		public enum GameItemType
		{
			None,
			Currency,
			Token,
			Ingredient,
			CardUnit,
			CardHero,
			EventScore,
			Equipment,
			LootPackages,
			CardShard,
			FeaturedSummonCurrency,
			LuckyBoard,
			BattlePassExp,
			Avatar,
			LiveOpsCurrency,
			GodShard,
			AltarShard,
			SoftCurrency,
			CardSkin
		}

		[Serializable]
		public enum ResourceType
		{
			None = -1,
			Experience,
			Coin,
			Gem,
			CardsIncome,
			CardsIncomeMax,
			SummonChip,
			EpicHeroSummonChip,
			EpicUnitSummonChip,
			Stamina,
			Soulstone,
			GreatSoulstone,
			SkipTicket,
			Herbs,
			WoodenPlank,
			IronShard,
			Rope,
			FireStone,
			IceStone,
			SnakeFang,
			MagicPaper,
			FineSteel,
			FineWood,
			Clover,
			ButterflyWing,
			LightningStone,
			BloodStone,
			SunlightShard,
			DragonHorn,
			StarDustOld,
			HarpyFeather,
			DragonBlood,
			UnicornHorn,
			FreeSummonChip,
			DailyReward,
			StaminaArena,
			DailyMissionReloadChip,
			Desert,
			Necropolis,
			FarLands,
			StormMountains,
			Wasteland,
			Outsiders,
			GreatForest,
			LostCoast,
			Kalam,
			Swamplands,
			FractionResource,
			CommonSummonChip,
			FreeCommonSummonChip,
			TowerStamina,
			MoonlightShard,
			XPBrewMelee,
			XPBrewRanged,
			XPBrewFlying,
			XPBrewMagic,
			FoodR1,
			FoodR2,
			FoodR3,
			FoodR4,
			FoodR5,
			SoulstoneNeutralT1,
			SoulstoneNeutralT2,
			SoulstoneNeutralT3,
			SoulstoneMeleeT1,
			SoulstoneMeleeT2,
			SoulstoneMeleeT3,
			SoulstoneRangedT1,
			SoulstoneRangedT2,
			SoulstoneRangedT3,
			SoulstoneFlyingT1,
			SoulstoneFlyingT2,
			SoulstoneFlyingT3,
			SoulstoneMagicT1,
			SoulstoneMagicT2,
			SoulstoneMagicT3,
			RareSkillTome,
			EpicSkillTome,
			LegendarySkillTome,
			RegularSummonChip,
			EliteSummonChip,
			HeroicSummonChip,
			MagicSummonChip,
			XPBrewHero,
			HeroSummonChip,
			PremiumSummonChip,
			SoulstoneHeroT1,
			SoulstoneHeroT2,
			SoulstoneHeroT3,
			RestoreStamina,
			RestoreArenaStamina,
			IncreaseCardsGap,
			StaminaRefill,
			ArenaBronzeMedal,
			ArenaSilverMedal,
			ArenaGoldMedal,
			ArenaRefresh,
			ArenaRefill,
			XPBoost,
			NFTSummonChip,
			DisableInterstitialAds,
			Essence,
			AdTicket,
			WheelOfFortuneSpin,
			UnknownSummonChip,
			SummonShard,
			SummonShardRed,
			GuildCoin,
			GuildExp,
			GuildBossEnergy,
			GuildWarEnergy,
			BattlePassExp,
			Pickaxe,
			SummonPumpkin,
			GodsSummonChip,
			GodsXP,
			AltarsXP,
			SummonXmasSock,
			XPBrew,
			SunShard,
			ClassPoint,
			CardLevelPoint,
			StarDust,
			GloryToken,
			RareFiber,
			EpicFiber,
			LegendaryFiber,
			ResetCardSkinToken,
			DungeonsAllEnergy,
			DungeonsFactionEnergy,
			FactionCoinBronze,
			FactionCoinSilver,
			FactionCoinGold,
			COUNT
		}

		public enum WeightFilterType
		{
			None,
			Slot,
			Set,
			Rarity,
			Rank,
			PrimaryStat
		}

		public enum WeightItemType
		{
			None,
			Slot,
			Set,
			Rarity,
			Rank,
			PrimaryStat,
			SecondaryStat,
			Count
		}

		public enum ResourceTypePos
		{
			CommonSummonChip,
			SummonChip,
			EpicUnitSummonChip,
			EpicHeroSummonChip,
			Soulstone,
			GreatSoulstone,
			SkipTicket,
			Herbs,
			WoodenPlank,
			IronShard,
			Rope,
			FireStone,
			IceStone,
			SnakeFang,
			MagicPaper,
			FineSteel,
			FineWood,
			Clover,
			ButterflyWing,
			LightningStone,
			BloodStone,
			SunlightShard,
			DragonHorn,
			StarDust,
			HarpyFeather,
			DragonBlood,
			UnicornHorn,
			Desert,
			Necropolis,
			FarLands,
			StormMountains,
			Wasteland,
			Outsiders,
			GreatForest,
			LostCoast,
			Kalam
		}

		public enum LootGroupType
		{
			And,
			Or,
			Choice,
			LuckyBoard
		}

		public enum AIMode
		{
			Random,
			Smart,
			Varied
		}

		public enum PurchasedCurrency
		{
			Gem,
			Coin,
			Money
		}

		public enum PurchasedProduct
		{
			Gem,
			Coin,
			Resource,
			Summon,
			Revive,
			Package
		}

		public enum WindowOpenWhen
		{
			Immediately,
			OnClosePrevious
		}

		public enum WindowType
		{
			None,
			Default,
			Static,
			Fullscreen
		}

		public enum RedirectType
		{
			None,
			Campaign,
			PVP,
			Shop,
			QuestDaily,
			QuestUnique
		}

		public enum RedirectZone
		{
			None,
			NotEnoughCoins,
			SummonCommon,
			SummonDaily,
			SummonHero,
			SummonUnit
		}

		public enum TimerStyleType
		{
			TypeGray,
			TypeViolet,
			TypeRed
		}

		public enum MaterialType
		{
			None,
			Grayscale
		}

		public enum ParticleArrowType
		{
			None,
			Default_Ball,
			Poison_Ball,
			Frost_Ball,
			Fire_Ball,
			Lightning_Wave,
			Blood_Ball,
			Default_Wave,
			Poison_Wave,
			Frost_Wave,
			Fire_Wave,
			Lightning_Ball,
			Blood_Wave,
			Summon_Ball,
			Bhaal_Ball,
			Vlada_Ball,
			GreenAltarBall,
			RedAltarBall,
			RogueDaggerBall
		}

		public enum CardParticleEffectsType
		{
			None,
			Default_Damage,
			Poison_Damage,
			Frost_Damage,
			Fire_Damage,
			Lightning_Damage,
			Blood_Damage,
			Boost,
			Cast,
			Death,
			Death_Boss,
			Deboost,
			Devine_Shield_Destroy,
			Fire_Boost,
			Grave,
			Heal,
			Poison_Boost,
			Revive,
			Spell_Use,
			Summoning,
			Transform,
			EatSpell,
			Grave_Square,
			Revive_Square,
			Spell_Use_Square,
			Cast_Square,
			Stealth_Square,
			Death_Square,
			Transform_Square,
			EatSpell_Square,
			Boost_Square,
			Deboost_Square,
			Fire_Boost_Square,
			BloodQueenAttack_Square,
			DemonKingAttack_Square,
			Devine_Shield_Destroy_Square,
			Heal_Square,
			Default_Damage_Square,
			Poison_Damage_Square,
			Frost_Damage_Square,
			Fire_Damage_Square,
			Lightning_Damage_Square,
			Blood_Damage_Square,
			Support_Buff,
			Support_Cast
		}

		public enum CardCanvasEffectsType
		{
			None,
			Devine_Shield,
			Boss_Shield,
			Target,
			Boost_Glow,
			Deboost_Glow,
			Stealth,
			Devine_Shield_Square,
			Enrage_Square,
			Target_Square,
			Madness,
			Fungus,
			Fungus_Square,
			HunterMark,
			Stealth_Square
		}

		public enum CardAnimationEffectsType
		{
			None,
			SecondChance,
			SupportSpellCast
		}

		public enum CardOrderEffectsType
		{
			Default,
			Overhead
		}

		public enum CardInfoPage
		{
			None = -1,
			Start,
			LevelCap,
			Max
		}

		public enum SoundName
		{
			MusicGame,
			MusicMenu,
			MusicBossFight,
			ScreensFade,
			PopUpHide,
			PopUpShow,
			Button,
			CardDrop,
			CardSelect,
			CardDeselect,
			CardDestroy,
			CardUnlock,
			CardResurrection,
			CardDropForUpgrade,
			HeroResurrection,
			LevelComplete,
			LevelFailed,
			Health,
			Damage,
			Buff,
			Debuff,
			Grave,
			Poison,
			Frost,
			Fire,
			Lightning,
			Evasion,
			ShieldDestroy,
			Transformation,
			MeleeAttack,
			RangeAttack,
			Coin,
			Gem,
			Star2,
			Star3,
			BoxOpen,
			LootDrop,
			SummonGatesStart,
			SummonGatesReady,
			SummoningInGame,
			LogoReveal,
			LogoDisappear,
			CardUpgrade,
			Trap,
			TipTray,
			WheelOfFortuneSpin,
			WheelOfFortuneWin,
			GuildBossAttack,
			TileDestroy,
			DiggerDoorOpen,
			SummonChipFull,
			CardUnlockX1,
			CardUnlockX10,
			CardFlipLegendary
		}

		public enum LockSlotType
		{
			Unlock,
			Rank,
			Ascension
		}

		public enum TutorialItemPosition
		{
			None,
			Up,
			Down
		}

		public enum TutorialArrowDirection
		{
			None,
			Up,
			Down
		}

		public enum TutorialArrowType
		{
			None,
			Arrow,
			Finger
		}

		public enum TutorialBacklightType
		{
			None,
			Up,
			Mask
		}

		public enum LockFeature
		{
			None,
			Artifacts,
			Dungeons,
			Tower,
			Arena,
			CardLevelUp,
			CardEvolve,
			CardAscend,
			CardAbilityUpgrade,
			Quests,
			Challenges,
			TownHall,
			GemMine,
			SparringPit,
			Market,
			FragmentSummon,
			Fuse,
			ActivityRewards,
			Codex,
			ArtifactAccessories,
			ReplayButton,
			SkipTicket,
			Foil,
			XpBoost,
			LiveOps,
			AutoEquipArtifacts,
			AdRewards,
			AdInterstitial,
			OfferStartTimeTriggers,
			TestSocket,
			Guilds,
			RequestGuildHelp,
			GuildLegendarySundayEvent,
			AdTicket,
			WheelOfFortune,
			LuckyBoard,
			Offerwall,
			AutoEquipDeck,
			TownHallCardClasses,
			TownHallLevelCap,
			CardConverter,
			CardSkins,
			DungeonFactions
		}

		public enum UnlockFeature
		{
			None,
			TownHallCardLevelCap
		}

		public enum ShopTabs
		{
			Packs,
			Bank,
			GemShop,
			Skins,
			Vip,
			Offers,
			None
		}

		public enum ShopStockLimitType
		{
			Unlimited,
			Daily,
			Weekly,
			Monthly,
			Once,
			Cooldown
		}

		public enum ShopPriceType
		{
			Inapp,
			SoftCurrency,
			Resource,
			Free
		}

		public enum BuildingType
		{
			GemMine,
			SparringPit
		}

		public enum TransitionPlace
		{
			None,
			Store,
			Market,
			Campaign,
			Dungeon,
			Arena,
			Tower
		}

		public enum FuseType
		{
			Main,
			Sub
		}

		public enum TimeStatisticKeys
		{
			Year,
			Month,
			Day,
			Week,
			DayOfWeek,
			Hour,
			Minute,
			Second,
			Timestamp,
			DataTime,
			ActiveTime
		}

		public enum LoginSourceType
		{
			Launch,
			Manual
		}

		public enum LoginProviderType
		{
			None,
			DeviceAndroid,
			DeviceIOS,
			GooglePlay,
			Facebook,
			AppleSignIn,
			CustomId,
			BackendLink
		}

		public enum LoginErrorType
		{
			Unknown,
			ErrorLinkedOther
		}

		public enum LiveOpsType
		{
			Upgrade,
			Summon,
			ArtifactUpgrade,
			ArtifactLoot
		}

		public enum SelectCardPopupSource
		{
			Fuse,
			SparringPit
		}

		public enum ConditionCompare
		{
			Equal,
			NotEqual,
			GreaterThan,
			GreaterThanOrEqual,
			LessThan,
			LessThanOrEqual
		}

		public enum SoulStoneType
		{
			None,
			Melee,
			Ranged,
			Hero,
			Neutral
		}

		public enum SacrificeTargetType
		{
			None,
			CardLevelUp,
			CardEvolve,
			CardAbilityUpgrade,
			Trait
		}

		public enum LiveOpsEventType
		{
			None,
			TournamentEvent,
			ProgressionEvent,
			SummonEvent_GuaranteedCard,
			SummonEvent_IncreasedDrops,
			FeaturedSummonEvent,
			BattlePassEvent,
			TempleRaiding,
			BattlePassTournamentEvent,
			ShopEvent,
			ShopSubEvent,
			TrophyRoadEvent,
			SeasonEvent
		}

		public enum RulesRowType
		{
			None,
			TitleRow_Text,
			Row_Image,
			Row_EventPoints,
			Row_Text
		}

		public enum NotificationType
		{
			None,
			LiveOpsStart,
			LiveOpsEnd,
			ArenaNewSeason,
			ArenaMilestone,
			ShopFreeEliteChip,
			DailyRewards,
			Tower,
			DailyQuests,
			FreeOffer,
			FullStamina,
			RestoredStamina,
			RestoredArenaStamina,
			GemMine,
			SparringPit,
			WheelOfFortuneFreeSpin,
			GuildRequestFragments,
			GuildWar
		}

		public enum NotificationMorningAddiction
		{
			None,
			BeforeMorning,
			AfterMorning
		}

		public enum CountryCode
		{
			None,
			AF,
			AX,
			AL,
			DZ,
			AS,
			AD,
			AO,
			AI,
			AQ,
			AG,
			AR,
			AM,
			AW,
			AU,
			AT,
			AZ,
			BS,
			BH,
			BD,
			BB,
			BY,
			BE,
			BZ,
			BJ,
			BM,
			BT,
			BO,
			BQ,
			BA,
			BW,
			BV,
			BR,
			IO,
			BN,
			BG,
			BF,
			BI,
			KH,
			CM,
			CA,
			CV,
			KY,
			CF,
			TD,
			CL,
			CN,
			CX,
			CC,
			CO,
			KM,
			CG,
			CD,
			CK,
			CR,
			CI,
			HR,
			CU,
			CW,
			CY,
			CZ,
			DK,
			DJ,
			DM,
			DO,
			EC,
			EG,
			SV,
			GQ,
			ER,
			EE,
			ET,
			FK,
			FO,
			FJ,
			FI,
			FR,
			GF,
			PF,
			TF,
			GA,
			GM,
			GE,
			DE,
			GH,
			GI,
			GR,
			GL,
			GD,
			GP,
			GU,
			GT,
			GG,
			GN,
			GW,
			GY,
			HT,
			HM,
			VA,
			HN,
			HK,
			HU,
			IS,
			IN,
			ID,
			IR,
			IQ,
			IE,
			IM,
			IL,
			IT,
			JM,
			JP,
			JE,
			JO,
			KZ,
			KE,
			KI,
			KP,
			KR,
			KW,
			KG,
			LA,
			LV,
			LB,
			LS,
			LR,
			LY,
			LI,
			LT,
			LU,
			MO,
			MK,
			MG,
			MW,
			MY,
			MV,
			ML,
			MT,
			MH,
			MQ,
			MR,
			MU,
			YT,
			MX,
			FM,
			MD,
			MC,
			MN,
			ME,
			MS,
			MA,
			MZ,
			MM,
			NA,
			NR,
			NP,
			NL,
			NC,
			NZ,
			NI,
			NE,
			NG,
			NU,
			NF,
			MP,
			NO,
			OM,
			PK,
			PW,
			PS,
			PA,
			PG,
			PY,
			PE,
			PH,
			PN,
			PL,
			PT,
			PR,
			QA,
			RE,
			RO,
			RU,
			RW,
			BL,
			SH,
			KN,
			LC,
			MF,
			PM,
			VC,
			WS,
			SM,
			ST,
			SA,
			SN,
			RS,
			SC,
			SL,
			SG,
			SX,
			SK,
			SI,
			SB,
			SO,
			ZA,
			GS,
			SS,
			ES,
			LK,
			SD,
			SR,
			SJ,
			SZ,
			SE,
			CH,
			SY,
			TW,
			TJ,
			TZ,
			TH,
			TL,
			TG,
			TK,
			TO,
			TT,
			TN,
			TR,
			TM,
			TC,
			TV,
			UG,
			UA,
			AE,
			GB,
			US,
			UM,
			UY,
			UZ,
			VU,
			VE,
			VN,
			VG,
			VI,
			WF,
			EH,
			YE,
			ZM,
			ZW
		}

		[Serializable]
		public enum GuildRoleAction
		{
			None,
			GuildEdit,
			PublishAnnouncement,
			JoinAcceptReject,
			FragmentsHelpRequest,
			FragmentsHelpSend,
			SelectChampions
		}

		public enum NotificationWindowType
		{
			Mission,
			EventScore,
			FragmentsReceived
		}

		public enum GuildBossDifficulty
		{
			None,
			Normal,
			Hard,
			Brutal,
			Insane,
			Hell,
			Eclipse
		}

		public enum GuildBossType
		{
			None,
			GuildBoss1,
			GuildBoss2
		}

		public enum GuildWarLeague
		{
			None,
			Bronze,
			Silver,
			Gold,
			Crystal
		}

		public enum GuildWarPosition
		{
			None,
			Citadel,
			WestBastion,
			Laboratory,
			MainGate,
			Library,
			EastBastion,
			Barracks,
			Armory,
			Storage,
			Port
		}

		public enum GuildWarReward
		{
			None,
			SeasonLeaderboard,
			MVPLeaderboardAttack,
			MVPLeaderboardDefend,
			VictoryChampion,
			VictoryBasic,
			Tie,
			Lose
		}

		public enum DayOfWeek
		{
			None,
			Monday,
			Tuesday,
			Wednesday,
			Thursday,
			Friday,
			Saturday,
			Sunday
		}

		public enum DeckType
		{
			SimpleDeck,
			ArenaDefendDeck,
			GuildBossDeck,
			GuildWarDefendDeck,
			GuildWarAttackDeck,
			GuildWarGodsDefendDeck,
			GuildWarGodsAttackDeck,
			DungeonFactions
		}

		public enum AutoEquipState
		{
			Locked,
			AutoEquip,
			AutoEquipWithAlert,
			Undo,
			NoPowerfulCards,
			NoLeaderCard
		}

		public enum EquipUnEquipEquipmentEventSource
		{
			Manually,
			AutoEquip,
			DeckAutoEquip
		}

		public enum AbilityPhaseOutType
		{
			None,
			Default,
			God
		}

		public enum OverrideCardItemId
		{
			None,
			RareCardForAscend,
			Gods
		}

		public enum TransitionTooltipItemType
		{
			None,
			Guilds
		}

		public enum CardClassType
		{
			None,
			Tank,
			Mage,
			Warrior,
			Support,
			Rogue
		}

		public enum BattleCardEffectBoostType
		{
			None,
			Boost,
			Deboost
		}

		public enum CardSkinState
		{
			None,
			Locked,
			Unassigned,
			UpgradeReady,
			MaxLevel,
			CodexUnassigned,
			Simple
		}

		public enum CardSkinsInspectMode
		{
			Unassigned,
			Max,
			Simple
		}
	}
	public enum DataEventCardXpPlace
	{
		Battle = 1,
		Brew,
		Sacrifice,
		SparringPit
	}
	public enum BattleCardUIDamageEffectType
	{
		None,
		Normal,
		Critical,
		Reduced
	}
	public enum BattleCardUIDeflectEffectType
	{
		None,
		Block,
		Evasion,
		Parry
	}
	public struct IapTransaction
	{
		public string ProductId;

		public string TransactionId;

		public string Payload;

		public bool IsSayPay;

		public bool IsSayKitBillingService;
	}
	public interface IAuthProvider
	{
		ConfigEnums.LoginProviderType Type { get; }

		bool IsInit { get; }

		bool IsAuth { get; }

		bool IsCanceled { get; }

		string LastToken { get; }

		string Icon { get; }

		Dictionary<string, object> AnalyticsValue { get; }

		UniTask<string> GetToken(CancellationToken cancellationToken);
	}
	public interface IModule
	{
		int Order { get; }
	}
	[Serializable]
	public class FeaturesBan
	{
		public bool Arena;

		public bool Guilds;

		public bool Liveops;

		public FeaturesBan()
		{
			throw null;
		}
	}
	public interface IError
	{
		string UserReadableMessage { get; }

		string Message { get; }

		string Description { get; }
	}
	public interface ILiveOpsEntity
	{
		string Id { get; }

		int Score { get; }

		int Rank { get; }

		string Avatar { get; }

		string Name { get; }

		int Position { get; }

		bool Subscription { get; }

		long UpdateTime { get; }
	}
	public interface INetworkResult
	{
		bool IsOk { get; }
	}
	public interface INetworkRequest
	{
		INetworkResult Result { get; }

		IError Error { get; set; }

		bool IsOk { get; }

		string AnalyticsName { get; }

		bool IsCheck { get; }

		UniTask Send(CancellationToken token);

		NetworkEventType WhatToDoWithError();
	}
	[Serializable]
	public enum NetworkCode
	{
		Ignored = -1,
		Success = 0,
		LogicError = 1,
		BadRequest = 2,
		RequestIsDead = 3,
		WrongSessionId = 16,
		WrongBuildHash = 17,
		WrongMD5Key = 18,
		WrongBundle = 19,
		PurchaseValidationFailed = 30,
		PurchaseValidationSeenBefore = 31,
		HasNoGuild = 40,
		FragmentHelpNotExist = 41,
		UserAlreadyInGuild = 42,
		GuildMessageNotFound = 43,
		UserHasNoGuild = 44,
		GuildIsNotExist = 45,
		UserRankToLower = 46,
		GuildIsFull = 47,
		UserHasPendingGuildOperation = 48,
		GuildHasPendingOperation = 49,
		UserNotChampion = 50,
		NotEnoughGuildChampions = 51,
		BattleAlreadyStarted = 52,
		PlayerDecksNotFound = 53,
		WarNotFound = 54,
		UnableSetChampion = 55,
		UnableSetChampionPosition = 56,
		FreePointsAlreadyCollect = 57,
		MaxBattleCountReached = 58,
		Conflict = 59
	}
	[Serializable]
	public enum NetworkEventType
	{
		WaitShow,
		WaitHide,
		ErrorUpdate,
		ErrorReLogin,
		ErrorInfo,
		ErrorRetry,
		CanIgnoreError,
		RequestIsOk
	}
	public class NetworkMail
	{
		public const int MAIL_ARENA_RESULT = 1;

		public const int MAIL_MAILBOX = 2;

		public int Code;

		public string UniqueId;

		public string Subject;

		public string Content;

		public NetworkMail()
		{
			throw null;
		}
	}
	public enum NetworkMode
	{
		Unknown,
		PlayFab,
		Nakama
	}
	[Serializable]
	public class NetworkPlayerSettings
	{
		public bool IsBanned;

		public FeaturesBan FeaturesBan;

		public NetworkPlayerSettings()
		{
			throw null;
		}
	}
	public static class VersionsUtils
	{
		private class BuildInfo
		{
			public string BuildVersion
			{
				get
				{
					throw null;
				}
				private set
				{
					throw null;
				}
			}

			public string BuildBranch
			{
				get
				{
					throw null;
				}
				private set
				{
					throw null;
				}
			}

			public BuildInfo(string text)
			{
				throw null;
			}
		}

		public static readonly Version VERSION_160;

		public static readonly Version VERSION_170;

		public static readonly Version VERSION_180;

		public static readonly Version VERSION_190;

		public static readonly Version VERSION_1100;

		public static readonly Version VERSION_1110;

		public static readonly Version VERSION_1120;

		public static readonly Version VERSION_1121;

		public static readonly Version VERSION_1130;

		public static readonly Version VERSION_1140;

		public static readonly Version VERSION_1150;

		public static readonly Version VERSION_1160;

		public static readonly Version VERSION_1170;

		public static readonly Version VERSION_1171;

		public static readonly Version VERSION_1180;

		public static readonly Version VERSION_1181;

		public static readonly Version VERSION_1190;

		public static readonly Version VERSION_1191;

		public static readonly Version VERSION_1192;

		public static readonly Version VERSION_1193;

		public static readonly Version VERSION_1194;

		public static readonly Version VERSION_1200;

		public static readonly Version VERSION_1201;

		public static readonly Version VERSION_1202;

		public static readonly Version VERSION_1203;

		public static readonly Version VERSION_1210;

		public static readonly Version VERSION_1211;

		public static readonly Version VERSION_1220;

		public static readonly Version VERSION_1221;

		public static readonly Version VERSION_1222;

		public static readonly Version VERSION_1230;

		public static readonly Version VERSION_1231;

		public static readonly Version VERSION_1232;

		public static readonly Version VERSION_1233;

		public static readonly Version VERSION_1234;

		public static readonly Version VERSION_1240;

		public static readonly Version VERSION_1250;

		public static readonly Version VERSION_1251;

		public static readonly Version VERSION_1252;

		public static readonly Version VERSION_1253;

		public static readonly Version VERSION_1254;

		public static readonly Version VERSION_1255;

		public static readonly Version VERSION_1260;

		public static readonly Version VERSION_1261;

		public static readonly Version VERSION_1262;

		public static readonly Version VERSION_1270;

		public static readonly Version VERSION_1275;

		public static readonly Version VERSION_1280;

		public static readonly Version VERSION_1281;

		public static readonly Version VERSION_1290;

		public static readonly Version VERSION_1291;

		public static readonly Version VERSION_1295;

		public static readonly Version VERSION_1296;

		public static readonly Version VERSION_1297;

		public static readonly Version VERSION_1300;

		public static readonly Version VERSION_1301;

		public static readonly Version VERSION_1305;

		public static readonly Version VERSION_1306;

		public static readonly Version VERSION_1307;

		public static readonly Version VERSION_1308;

		public static readonly Version VERSION_1309;

		public static readonly Version VERSION_1311;

		public static readonly Version VERSION_1320;

		public static readonly Version VERSION_1325;

		public static readonly Version VERSION_1326;

		public static readonly Version VERSION_1330;

		public static readonly Version VERSION_1334;

		public static readonly Version VERSION_1335;

		public static readonly Version VERSION_1336;

		public static readonly Version VERSION_1337;

		public static readonly Version VERSION_1340;

		public static readonly Version VERSION_1345;

		public static readonly Version VERSION_1346;

		public static readonly Version VERSION_1347;

		public static readonly Version VERSION_1350;

		public static readonly Version VERSION_1355;

		public static readonly Version VERSION_13512;

		private static BuildInfo _buildInfo;

		public static readonly List<Version> TempVersions;

		private static int _buildVersionInt;

		public static Version AppVersion;

		public static Version CodeVersion
		{
			get
			{
				throw null;
			}
		}

		public static string VersionNumberString
		{
			get
			{
				throw null;
			}
		}

		public static string VersionNumberUnderlineString
		{
			get
			{
				throw null;
			}
		}

		public static string BuildVersion
		{
			get
			{
				throw null;
			}
		}

		public static string BuildBranch
		{
			get
			{
				throw null;
			}
		}

		public static int BuildVersionInt
		{
			get
			{
				throw null;
			}
		}

		public static string AppVersionFormatted
		{
			get
			{
				throw null;
			}
		}

		public static int NativeCodeVersion
		{
			get
			{
				throw null;
			}
		}

		private static BuildInfo InitBuildInfo()
		{
			throw null;
		}

		public static bool IsEqualToCurrent(string toCompare)
		{
			throw null;
		}

		public static bool IsVersionNewer(Version versionBase, Version versionCheck)
		{
			throw null;
		}

		public static bool IsVersionNewerOrSame(Version versionBase, Version versionCheck)
		{
			throw null;
		}

		public static bool IsVersionOlder(Version versionBase, Version versionCheck)
		{
			throw null;
		}

		public static bool IsVersionOlderOrSame(Version versionBase, Version versionCheck)
		{
			throw null;
		}

		public static bool IsVersionSame(Version versionBase, Version versionCheck)
		{
			throw null;
		}

		static VersionsUtils()
		{
			throw null;
		}
	}
}
namespace BlackDeck.Network
{
	[Serializable]
	public class NetworkPlayer
	{
		[Serializable]
		public sealed class PlayerCredentials
		{
			public ConfigEnums.LoginProviderType Type
			{
				get
				{
					throw null;
				}
				private set
				{
					throw null;
				}
			}

			public string Token
			{
				get
				{
					throw null;
				}
				private set
				{
					throw null;
				}
			}

			public PlayerCredentials(ConfigEnums.LoginProviderType type, string token)
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public bool HasLink
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public string AlternativeId
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public string AlternativeToken
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public string DisplayName
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Avatar
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DateTime TimeCreate
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public DateTime TimeUpdate
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public Dictionary<string, long> Statistics
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public List<PlayerCredentials> Credentials
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public bool IsSafe
		{
			get
			{
				throw null;
			}
		}

		public bool AlternativeDelete
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public PlayerCredentials GetCredentials(ConfigEnums.LoginProviderType type)
		{
			throw null;
		}

		public long GetStatistics(string statisticName, long defaultValue)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public NetworkPlayer()
		{
			throw null;
		}

		private bool <get_IsSafe>b__42_0(PlayerCredentials credential)
		{
			throw null;
		}
	}
}
namespace BlackDeck.Config
{
	public enum CardPropertyType
	{
		None,
		Level,
		Exp,
		RarityType,
		Rank,
		Ascension,
		AbilityLevel0,
		AbilityLevel1,
		AbilityLevel2,
		AbilityLevel3,
		AttackType,
		AttackPattern,
		AttackTargetCount,
		Strength,
		Accuracy,
		SpellBlock,
		CriticalChance,
		CriticalDamage,
		StrengthPercentage,
		AbilitySlotCount,
		EquipmentSlotCount,
		AbilityName,
		AbilityType,
		AbilityTargetCount,
		AbilityTargetType,
		AbilityTargetFilterType,
		AbilityTurns,
		AbilityLimit,
		AbilityDuration,
		AbilityChanceOfTrigger,
		AbilityValue,
		AbilityValueType,
		EquipName,
		EquipFraction,
		EquipSlot,
		AbilityTargetLimit,
		AbilityLimitPerTurn,
		CustomValue,
		AntiCriticalChance,
		AntiCriticalDamage,
		LimitTriggersPerTurn
	}
}
namespace BlackDeck.UI
{
	public interface ICleanNameProvider
	{
		string Name { get; }

		string CleanName
		{
			get
			{
				throw null;
			}
		}
	}
}
