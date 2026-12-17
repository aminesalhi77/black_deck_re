using System;
using System.Runtime.CompilerServices;

namespace BlackDeck.Features;

public class FeatureLevelUpEquipment : FeatureBase, IFeatureLevelUpEquipment, IFeature
{
	[CompilerGenerated]
	private Action<IDataLevelUpEquipmentChanged> m_OnLevelUpEquipmentChanged;

	public EUpgradeOption UpgradeOption { get; private set; }

	public event Action<IDataLevelUpEquipmentChanged> OnLevelUpEquipmentChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	private void InvokeOnLevelUpEquipmentChanged(IEventBase eventBase)
	{
	}

	public void LevelUpEquipment(ulong equipmentId, string? cardId, EUpgradeOption upgradeOption)
	{
	}

	public float GetMaxPrimaryStatEquipment(IDataModelEquipment equipment)
	{
		return 0f;
	}

	public float GetMaxPrimaryStatEquipment(int rank, EquipmentSlot slot, EquipmentAttributeType type)
	{
		return 0f;
	}

	public int GetPriceLevelUpEquipment(IDataModelEquipment equipment)
	{
		return 0;
	}

	public float GetLevelUpEquipmentValue(IDataModelEquipment equipment)
	{
		return 0f;
	}

	public bool IsCanLevelUpForCoins(IDataModelEquipment equipment)
	{
		return false;
	}

	public bool IsEquipementAtMaxLevel(IDataModelEquipment equipment)
	{
		return false;
	}

	public int AttributeLevelUnlock(IDataModelEquipment equipment, int attributeIndex)
	{
		return 0;
	}

	public IDataModelEquipment GetEquipmentUpgradeLevel(IDataModelEquipment equipment, int level)
	{
		return null;
	}

	public string GetChanceKey(IDataModelEquipment equipment)
	{
		return null;
	}
}
