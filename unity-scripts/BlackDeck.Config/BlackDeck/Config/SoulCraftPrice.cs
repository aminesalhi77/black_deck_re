using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class SoulCraftPrice : ISoulCraftPrice, ISerializationCallbackReceiver
{
	[SerializeField]
	internal ConfigEnums.ResourceType TargetResourceType;

	[SerializeField]
	internal int Price;

	private ObscuredInt _obscuredTargetResourceType;

	private ObscuredInt _obscuredPrice;

	ConfigEnums.ResourceType ISoulCraftPrice.TargetResourceType => ConfigEnums.ResourceType.Experience;

	int ISoulCraftPrice.Price => 0;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
