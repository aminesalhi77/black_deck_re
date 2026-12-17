using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class EquipmentElementConfig : IConfigEquipmentElement
{
	[SerializeField]
	private EquipmentSlot _slot;

	[SerializeField]
	private string _iconName;

	[SerializeField]
	private string _desctiptionLocKey;

	public EquipmentSlot Slot => EquipmentSlot.None;

	public string IconName => null;

	public string NameKey => null;
}
