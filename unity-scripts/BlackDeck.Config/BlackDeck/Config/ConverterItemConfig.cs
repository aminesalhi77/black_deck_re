using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConverterItemConfig : IConfigConverterItem, ISerializationCallbackReceiver
{
	[SerializeField]
	private string id;

	[SerializeField]
	private string category;

	[SerializeField]
	private ConfigEnums.ResourceType inputResource;

	[SerializeField]
	private int inputAmount;

	[SerializeField]
	private ConfigEnums.ResourceType outputResource;

	[SerializeField]
	private int outputAmount;

	private ObscuredInt _obscuredInputResource;

	private ObscuredInt _obscuredInputAmount;

	private ObscuredInt _obscuredOutputResource;

	private ObscuredInt _obscuredOutputAmount;

	public string Id => null;

	public string Category => null;

	public ConfigEnums.ResourceType InputResource => ConfigEnums.ResourceType.Experience;

	public int InputAmount => 0;

	public ConfigEnums.ResourceType OutputResource => ConfigEnums.ResourceType.Experience;

	public int OutputAmount => 0;

	public ConverterItemConfig(string[] value)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
