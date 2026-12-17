using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ResourcePrice : IResourcePrice, ISerializationCallbackReceiver
{
	public ConfigEnums.ResourceType resourceType;

	public int resourceAmount;

	private ObscuredInt _obscuredResourceType;

	private ObscuredInt _obscuredResourceAmount;

	[JsonIgnore]
	public ConfigEnums.ResourceType ResourceType => ConfigEnums.ResourceType.Experience;

	[JsonIgnore]
	public int ResourceAmount => 0;

	internal ResourcePrice(ConfigEnums.ResourceType resourceType, int resourceAmount)
	{
	}

	public IResourcePrice ConvertType(ConfigEnums.ResourceType newType, float amountMultiplier = 1f)
	{
		return null;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
