using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ResourceDropValue : IResourceDropValue, ISerializationCallbackReceiver
{
	[SerializeField]
	private ConfigEnums.ResourceType resourceType;

	[SerializeField]
	private int value;

	private ObscuredInt _obscuredResourceType;

	private ObscuredInt _obscuredValue;

	public ConfigEnums.ResourceType ResourceType => ConfigEnums.ResourceType.Experience;

	public int Value => 0;

	public ResourceDropValue(ConfigEnums.ResourceType resourceType, int value)
	{
	}

	public ResourceDropValue(ConfigEnums.ResourceType resourceType, string value)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
