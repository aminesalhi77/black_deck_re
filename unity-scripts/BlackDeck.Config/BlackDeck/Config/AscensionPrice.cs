using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class AscensionPrice : IAscensionPrice, ISerializationCallbackReceiver
{
	[SerializeField]
	internal ConfigEnums.AttackTypes AttackType;

	[SerializeField]
	internal bool IsHero;

	[SerializeField]
	internal ConfigEnums.RarityType Rarity;

	[SerializeField]
	internal int Ascension;

	[SerializeField]
	internal List<ResourcePrice> PriceItems;

	private ObscuredInt _obscuredAscension;

	ConfigEnums.AttackTypes IAscensionPrice.AttackType => ConfigEnums.AttackTypes.Melee;

	bool IAscensionPrice.IsHero => false;

	ConfigEnums.RarityType IAscensionPrice.Rarity => ConfigEnums.RarityType.None;

	int IAscensionPrice.Ascension => 0;

	IReadOnlyList<IResourcePrice> IAscensionPrice.PriceItems => null;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
