using BlackDeck.Config;
using UnityEngine;

namespace BlackDeck;

internal class BattleCardEffectUIData : IBattleCardEffectUIData
{
	private readonly CardPropertyType _statEffectType;

	public IBattleCard BattleCard { get; }

	public IBattleCardEffect BattleCardEffect { get; }

	public IConfigEquipmentEffect EquipmentEffect { get; }

	public BattleCardEffectStatus BattleCardEffectStatus { get; }

	public ConfigEnums.AbilityType SuppressedType { get; }

	public IConfigSetEquipment ConfigSetEquipment { get; }

	public int CurrentDuration { get; }

	public int Duration { get; }

	public Color Color { get; }

	public bool IsDebug { get; }

	public float DistributedAbilityValue { get; }

	public int DistributedAbilityCurrentValue { get; }

	public float Value { get; private set; }

	public float CustomValue { get; private set; }

	public float CurrentValue { get; private set; }

	public int CurrentLimit { get; }

	public int Limit { get; }

	public ConfigEnums.AbilityEffectQualityType EffectQuality { get; }

	public bool IsFoilEffect { get; }

	public BattleCardEffectUIData(IBattleCard battleCard, IBattleCardEffect cardEffect, IConfigSetEquipment configSetEquipment, Color color, BattleCardEffectStatus status, bool isDebug)
	{
	}

	public BattleCardEffectUIData(IConfigEquipmentEffect effect, IConfigSetEquipment configSetEquipment, Color color, BattleCardEffectStatus status, bool isDebug)
	{
	}

	public BattleCardEffectUIData(float statValue, CardPropertyType statEffectType, Color color, BattleCardEffectStatus status, bool isDebug)
	{
	}

	public string GetEffectIcon()
	{
		return null;
	}

	public bool IsShowCard()
	{
		return false;
	}

	public bool IsSquare()
	{
		return false;
	}

	public string GetCardIconName()
	{
		return null;
	}

	public string GetLabel()
	{
		return null;
	}

	public bool TryMerge(BattleCardEffectUIData other)
	{
		return false;
	}

	public string GetEffectLocalizationKey()
	{
		return null;
	}

	private int GetDuration()
	{
		return 0;
	}

	private int GetCurrentDuration()
	{
		return 0;
	}

	private bool CheckResurrectDuration(out int stateResurrectTurnUi)
	{
		stateResurrectTurnUi = default;
		return false;
	}
}
