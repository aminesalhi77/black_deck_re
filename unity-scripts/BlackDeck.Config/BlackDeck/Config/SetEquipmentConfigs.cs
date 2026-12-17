using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
[CreateAssetMenu(fileName = "SetEquipmentConfigs", menuName = "ScriptableObject/Equipment/SetEquipmentConfigs", order = 101)]
public class SetEquipmentConfigs : BaseConfig, IConfigsSetEquipment
{
	private Dictionary<string, IConfigSetEquipment> _setsCache;

	[SerializeField]
	private List<SetEquipmentConfig> setEquipmentConfigs;

	IReadOnlyList<IConfigSetEquipment> IConfigsSetEquipment.SetEquipmentConfigs => null;

	public IConfigSetEquipment Get(string setId)
	{
		return null;
	}
}
