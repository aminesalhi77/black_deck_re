using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class DataResource : IDataResource, ISerializationCallbackReceiver
{
	[SerializeField]
	internal ConfigEnums.ResourceType resourceType;

	[SerializeField]
	internal int count;

	private ObscuredInt _obscuredResourceType;

	private ObscuredInt _obscuredCount;

	ConfigEnums.ResourceType IDataResource.ResourceType => ConfigEnums.ResourceType.Experience;

	int IDataResource.Count => 0;

	public DataResource(ConfigEnums.ResourceType resourceType, int count)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
