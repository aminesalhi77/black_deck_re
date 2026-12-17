using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace BlackDeck.Config;

[Serializable]
public class ItemGenerationDefinitionConfig : IConfigItemGenerationDefinition
{
	[SerializeField]
	private string id;

	[SerializeField]
	[FormerlySerializedAs("slotKey")]
	private string slot;

	[FormerlySerializedAs("setIdKey")]
	[SerializeField]
	private string set;

	[SerializeField]
	[FormerlySerializedAs("rarityKey")]
	private string rarity;

	[SerializeField]
	[FormerlySerializedAs("rankKey")]
	private string rank;

	[SerializeField]
	private string primaryStat;

	[SerializeField]
	private List<string> stats;

	public string Id => null;

	public string SlotKey => null;

	public string SetIdKey => null;

	public string RarityKey => null;

	public string RankKey => null;

	public string PrimaryStatKey => null;

	public IReadOnlyList<string> Stats => null;

	public ItemGenerationDefinitionConfig(string[] value)
	{
	}
}
