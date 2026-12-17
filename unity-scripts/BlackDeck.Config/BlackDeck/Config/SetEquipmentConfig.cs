using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SetEquipmentConfig", menuName = "ScriptableObject/Equipment/SetEquipmentConfig", order = 101)]
public class SetEquipmentConfig : BaseConfig, IConfigSetEquipment
{
	[SerializeField]
	[Header("Info")]
	private string id;

	[SerializeField]
	private string iconName;

	[SerializeField]
	private string textIconName;

	[SerializeField]
	private Color iconColor;

	[SerializeField]
	private ConfigEnums.FractionType fraction;

	[Header("Effects")]
	[SerializeField]
	private int countToBonus;

	[SerializeField]
	private List<EquipmentEffectConfig> effectConfigs;

	[SerializeField]
	private List<AbilityBaseObject> abilities;

	[Header("Equipments")]
	[SerializeField]
	private List<EquipmentElementConfig> equipmentElement;

	[Header("Auto equip")]
	[SerializeField]
	private float autoEquipWeight;

	[SerializeField]
	private List<SetEquipmentAutoEquipTag> autoEquipTags;

	public string Id => null;

	string IConfigSetEquipment.IconName => null;

	string IConfigSetEquipment.TextIconName => null;

	Color IConfigSetEquipment.IconColor => default;

	ConfigEnums.FractionType IConfigSetEquipment.Fraction => ConfigEnums.FractionType.None;

	int IConfigSetEquipment.CountToBonus => 0;

	IReadOnlyList<IConfigEquipmentEffect> IConfigSetEquipment.Effects => null;

	IReadOnlyList<IConfigAbilityBase> IConfigSetEquipment.Abilities => null;

	float IConfigSetEquipment.AutoEquipWeight => 0f;

	IReadOnlyList<IConfigSetEquipmentAutoEquipTag> IConfigSetEquipment.AutoEquipTags => null;

	IReadOnlyList<IConfigEquipmentElement> IConfigSetEquipment.EquipmentElement => null;

	public string NameLocKey => null;

	public string DescriptionLocKey => null;

	public IConfigEquipmentElement GetEquipmentElementConfig(EquipmentSlot slot)
	{
		return null;
	}
}
