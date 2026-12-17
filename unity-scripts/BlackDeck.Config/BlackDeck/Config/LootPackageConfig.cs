using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class LootPackageConfig : ILootPackage, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("Package")]
	internal string id;

	[SerializeField]
	[FromCsv("Name")]
	internal string name;

	[SerializeField]
	[FromCsv("Description")]
	internal string description;

	[SerializeField]
	[FromCsv("Icon")]
	internal string icon;

	[SerializeField]
	[FromCsv("AdditionalIcon")]
	internal string additionalIcon;

	[SerializeField]
	[FromCsv("SortPriority")]
	internal int sortPriority;

	[SerializeField]
	[FromCsv("Color")]
	internal Color color;

	[SerializeField]
	[FromCsv("Group mode")]
	internal ConfigEnums.LootGroupType groupMode;

	[SerializeField]
	[HideInInspector]
	internal string[]? itemGroupRaw;

	[SerializeField]
	private GameItemGroup gameItemGroup;

	string ILootPackage.Id => null;

	string ILootPackage.Name => null;

	string ILootPackage.Description => null;

	string ILootPackage.Icon => null;

	public string AdditionalIcon => null;

	int ILootPackage.SortPriority => 0;

	Color ILootPackage.Color => default;

	ConfigEnums.LootGroupType ILootPackage.GroupMode => ConfigEnums.LootGroupType.And;

	IGameItemGroup ILootPackage.GameItemGroup => null;

	public void ParseGameItemGroup(string[] value)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
